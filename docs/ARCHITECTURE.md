# Ninja Hangman â€” Architettura iniziale

**Stato:** proposta da validare con un prototipo tecnico.

## Principi
1. Separare le regole del gioco dall'interfaccia MAUI.
2. Il server Ã¨ l'autoritÃ  per le partite multiplayer.
3. Tenere la parola segreta sul server e inviare al client solo lo stato necessario.
4. Usare gli eventi realtime come notifiche, non come unica fonte dello stato.
5. Ridurre le dipendenze finchÃ© il motore locale non Ã¨ verificato.
6. Ogni SDK/backend va introdotto solo dopo un caso d'uso e un test.

## Componenti previsti
- **MAUI:** schermate, navigazione, input, animazioni e accessibilitÃ .
- **Game domain:** regole C# indipendenti da MAUI e dalla rete.
- **Application services:** orchestrazione dei casi d'uso.
- **Infrastructure adapters:** integrazioni backend e persistenza.

Il Domain mantiene la parola segreta in `Round.SecretWord` senza esporla dalla sua API pubblica; stato, lettere tentate e lettere rivelate sono consultabili. `GameSession.RoundResults` e `RoundResult` sono modelli Domain grezzi: `RoundResult` è pubblico e contiene la parola originale e normalizzata. Non restituire né serializzare direttamente oggetti Domain verso i client.

## Proposta del progetto `NinjaHangman.Application`

Il progetto sarà una libreria .NET senza riferimenti a MAUI, host server, autenticazione o storage concreti. L'unica dipendenza di progetto consentita è `NinjaHangman.Domain`; le astrazioni per storage e coordinamento sono porte definite in Application, implementate dagli host/adattatori futuri. Android/MAUI e il server potranno essere consumer indipendenti dello stesso livello applicativo.

Struttura logica proposta (non ancora implementata):
- `Matches/MatchCoordinator`: casi d'uso per creare/recuperare una partita, avviare un round, inviare un tentativo, richiedere lo spareggio, arrendersi/abbandonare e processare una scadenza.
- `Authorization/MatchAuthorizationService`: verifica membership e ruolo richiesto usando gli ID dei partecipanti registrati per la partita.
- `Projections/MatchViewFactory`: produce solo DTO applicativi immutabili; non restituisce `GameSession`, `Round` o `RoundResult`.
- `Contracts/Commands` e `Contracts/Views`: comandi e viste applicative indipendenti dal protocollo di trasporto.
- `Abstractions/IMatchStore`: carica dati e stato persistito e registra transizioni con revisione attesa e chiave idempotente; le implementazioni concrete sono fuori da Application.
- `Abstractions/IMatchExecutionGate`: serializza i comandi concorrenti per partita nel processo. Nei deployment multi-istanza la persistenza deve inoltre applicare un commit atomico/version check distribuito; il gate locale non basta.

Il coordinatore riceve un `AuthenticatedUserId` (o valore equivalente) fornito dall'host dopo l'autenticazione; non accetta un `MatchPlayer` scelto dal client. Lo associa al partecipante registrato, ricava `MatchPlayer` e ruolo atteso, autorizza l'operazione e solo allora chiama il Domain. L'autenticazione non entra in Application. Le operazioni e il risultato vengono salvati atomicamente prima di produrre risposte o notifiche; in caso di conflitto/retry si ricarica lo stato committed e si restituisce l'esito già registrato per la stessa chiave idempotente.

Le viste attive e concluse restano quelle descritte nella sezione sulle proiezioni. Serve inoltre `MatchForfeitView` per resa/abbandono: vincitore, giocatore che ha perso, motivo e punteggio già registrato; non contiene un risultato né la parola del round interrotto. Una query autorizzata restituisce una vista discriminata per lo stato corrente (partita attiva, round appena concluso, partita conclusa per risultato o forfeit), con revisione/sequence number per riconciliare reconnect. Il Setter non riceve nuovamente la parola dal server durante il round; la UI conserva l'input già scelto.

Per costruire `PlayerGameView`, il Domain deve offrire una misura sicura degli slot della parola attiva: oggi `Round.SecretWord` è internal e non c'è un'API pubblica per leggerne la lunghezza. La misura non deve esporre stringa, caratteri o hash riutilizzabili per ricostruirla.

### Persistenza e riavvio

Il Domain misura il timer con timestamp monotoni e `GameSession` non espone attualmente un contratto di snapshot/ripristino. Di conseguenza, la sola persistenza di `deadlineUtc` e dei campi visibili non consente oggi di ricostruire una sessione attiva tramite le API pubbliche. Prima del multiplayer persistente va scelto e implementato un confine di rehydration indipendente da Application: snapshot/versione definiti dal Domain oppure replay deterministico di transizioni committed. In entrambi i casi la parola attiva è dato server-side riservato e va protetta come segreto persistito; non va inclusa in log o viste.

Il record persistito deve mantenere una deadline assoluta UTC autorevole e la revisione della partita. Al riavvio, l'applicazione confronta la deadline con l'orologio UTC server-side: se scaduta, serializza la scadenza con gli altri comandi e la registra; se ancora valida, ricostruisce la sessione e il timer Domain con il tempo residuo. Il timestamp monotono di un processo non viene mai persistito né confrontato tra processi. Durante il normale funzionamento il Domain resta arbitro della transizione di timeout; scheduler/host sono solo trigger di `ProcessExpiry(matchId)` e la stessa sezione critica decide l'ordine tra tentativo e timeout.

### Strategie di ripristino: snapshot o replay

`GameSession` oggi non può essere ricostruita fedelmente da un consumer: i costruttori pubblici creano solo una sessione nuova; stato, risultati, round corrente e timestamp monotono sono privati o impostabili solo tramite transizioni. `Round.Guess()`, `Expire()`, `Abort()` e `FinishRound()` sono interni. `RoundResult` è ricostruibile come record, ma non esiste un'API per reinserirlo nella sessione. Serve quindi un contratto di rehydration esplicito e versionato nel Domain; Application non deve ricorrere a reflection o ricostruire la partita chiamando comandi fittizi.

**Snapshot versionato.** Un record di ripristino dovrebbe includere versione dello schema e delle regole, primo Setter, stato match, richieste/proponente dello spareggio, round e ruoli attivi, lettere tentate e rivelate, errori residui, esiti e risultati conclusi, punteggi/vincitore/forfeit e identificativo/versione della policy di validazione. Per un round attivo deve conservare la parola originale; la forma normalizzata va conservata oppure resa riproducibile fissando la versione della normalizzazione. I risultati conclusi includono entrambe le forme della parola secondo il contratto Domain corrente. Gli invarianti vanno validati al ripristino, non fidandosi ciecamente del payload.

Il timestamp monotono non è persistibile. Lo storage conserva separatamente una deadline UTC autorevole; al restore il livello applicativo calcola il tempo residuo e il Domain avvia il timer monotono con quel residuo. Se la deadline è già passata, il timeout deve essere registrato serialmente prima di servire la partita. Il Domain avrebbe bisogno di snapshot immutabile, `CaptureSnapshot()` e factory di restore controllata (o API equivalenti), compreso lo stato interno di `Round`; non esporre setter o mutatori generici.

**Event sourcing con replay deterministico.** Occorrerebbe introdurre eventi di dominio versionati per round avviato, tentativo accettato, richiesta di spareggio, scadenza, risultato registrato e resa/abbandono. L'ordine committed degli eventi preserva l'alternanza D-008 e determina il primo richiedente dello spareggio. Il replay deve applicare eventi già validati, senza consultare l'orologio corrente o rivalidare le parole contro un dizionario che potrebbe essere cambiato; altrimenti non è deterministico. Gli eventi di avvio contengono la parola segreta e i risultati conclusi la conservano: stream e backup richiedono protezione server-side equivalente a quella degli snapshot. La deadline UTC resta metadato persistito/autorità temporale, non un timestamp monotono nell'evento.

**Confronto e scelta MVP.** Entrambe le opzioni preservano D-008–D-010 solo se la prima richiesta di spareggio è registrata in ordine atomico, il timeout è una transizione committed e la parola non viene proiettata prima del risultato. Entrambe devono conservare risultati conclusi senza mutabilità retroattiva e tenere fuori da viste/log non autorizzati la parola attiva. Lo snapshot è più semplice da implementare e verificare per una partita breve con cinque round al massimo; resta però necessario versionare lo schema, validare gli invarianti e pianificare migrazioni tra versioni. Il replay offre audit e ricostruzione storica, ma richiede un catalogo di eventi, upcaster/compatibilità per ogni versione, gestione della policy di validazione e test di replay; è complessità non necessaria per l'MVP. **Raccomandazione: snapshot Domain versionato, commit atomico con revisione e deadline UTC persistita separatamente.** Conservare un audit log applicativo se richiesto, senza farne la fonte di rehydration del Domain. Passare a event sourcing solo quando auditabilità o ricostruzione storica diventano requisiti espliciti.

I test di snapshot devono coprire round non iniziato, round attivo con tentativi e tempo residuo, spareggio pending con entrambe le richieste e primo proponente, spareggio attivo, partita conclusa per punteggio/spareggio/forfeit, risultati e punteggi identici dopo round-trip, deadline scaduta e payload/versione/invarianti non validi. Devono anche provare che la parola inclusa nello stato persistito non trapeli nelle proiezioni attive e che il round interrotto da resa/abbandono non acquisisca un risultato. Un eventuale replay richiede inoltre test di sequenze deterministiche, ordine concorrente/committed, retry, compatibilità/upcasting degli eventi e indipendenza da orologio e dizionario correnti.

### Validazione delle parole

`IWordProfanityValidator` è una porta Domain sincrona iniettata in `GameSession`, quindi il motore è sostituibile e i test possono usare policy deterministiche. `FileWordProfanityValidator` è un'implementazione concreta Domain: il costruttore predefinito legge una risorsa incorporata, senza dipendere da un percorso filesystem; il costruttore con percorso è un'opzione esplicita per file esterni. Il dizionario incorporato è italiano e collegato da `docs/italian-profanity.txt`; quando la policy non è disponibile la validazione fallisce in modo esplicito, non permissivo.

Per il riuso server-side si può mantenere il validatore incorporato per il comportamento locale corrente e consentire all'host di iniettare una policy alternativa. La scelta della policy/lingua per partita appartiene alla configurazione applicativa, ma la stessa policy deve restare associata alla sessione durante tutti i round e il suo identificativo/versione va persistito per una riproduzione coerente. Il contratto attuale non identifica una lingua e non supporta selezione multi-lingua: la strategia linguistica e il mantenimento del dizionario vanno decisi prima di aggiungere lingue. Non cambiare implicitamente il dizionario o il comportamento M1.

### Confine e proiezioni applicative

Il livello applicativo orchestra i casi d'uso e traduce tra comandi/proiezioni di trasporto e API Domain; il Domain resta il motore delle regole, senza dipendenze da identità, rete, persistenza o UI. Usare almeno queste forme logiche (i nomi e la tecnologia di trasporto sono da definire nell'implementazione):

- `PlayerGameView`: stato partita e round attivo, giocatori associati ai ruoli, punteggi, lettere tentate/rivelate, errori e numero di slot; nessun riferimento a `GameSession` o `Round` e nessuna parola segreta o informazione per ricostruirla. Poiché il livello applicativo non può leggere `Round.SecretWord`, il Domain deve fornire esplicitamente una proiezione sicura della lunghezza senza esporre la stringa. L'API attuale non offre ancora questa proiezione. La vista è destinata a entrambi i giocatori durante il round.
- `RoundCompletedView`: numero/tipo round, ruoli, vincitore, esito, motivo di conclusione, errori e parola segreta. Può essere creata e inviata a entrambi solo dopo che il server ha registrato definitivamente il risultato del round. Non serializzare direttamente `RoundResult`: il livello applicativo costruisce la vista conclusiva dopo il commit, trattando `SecretWordOriginal` e `SecretWordNormalized` come dati riservati fino a quel momento.
- `MatchResultView` (separata, se necessaria): esito finale della partita e punteggi; non va confusa con la vista del round concluso né deve rivelare un round interrotto per resa/abbandono.
- `GameCommand`: comando applicativo (ad esempio invio di lettera, richiesta spareggio, resa/abbandono); l'ID partita e l'idempotency key identificano la richiesta. Il giocatore/ruolo dichiarato dal client non costituisce identità attendibile.

La parola proposta arriva al server come input del comando di avvio round e resta nello stato Domain/server. La risposta al Setter non deve includerla nuovamente durante il round; la UI può conservare localmente l'input già noto. Il Guesser riceve `PlayerGameView` e le lettere rivelate. Quando un round termina con un risultato registrato (vittoria, sconfitta per errori o timeout), il server persiste prima il risultato e poi rende disponibile a entrambi `RoundCompletedView`, con la parola rivelata. Timeout e normale conclusione del round non interrompono il flusso di partita previsto da D-008. Resa o abbandono concludono invece l'intera partita: non registrano un risultato/punto per il round interrotto, preservano quelli precedenti e non generano per quel round una `RoundCompletedView`. Non usare `RoundResult` come risposta API, evento realtime, log o record leggibile direttamente dal client.

### Identità e autorizzazione

Il middleware/adattatore di autenticazione verifica la credenziale e produce un principal con ID stabile. Un `MatchAuthorizationService` o componente equivalente carica i partecipanti della partita, associa il principal al posto `MatchPlayer.PlayerOne/PlayerTwo` e verifica appartenenza, stato e ruolo richiesto. Solo dopo questi controlli l'application service invoca il Domain passando il `MatchPlayer` ricavato dal server, mai quello indicato dal client. Il Domain non autentica né autorizza: le sue API che accettano `MatchPlayer` si fidano del chiamante. Un client non deve poter scegliere Setter, Guesser, proponente dello spareggio o giocatore che abbandona tramite un campo non verificato.

### Coordinamento, timer e concorrenza

Per ogni partita, un `MatchCoordinator`/application service carica o ricostruisce lo stato Domain e applica un comando alla volta. La sezione critica deve includere controllo di versione/stato, autorizzazione del ruolo, transizione Domain, registrazione idempotente del comando e persistenza atomica. In un singolo processo può essere un lock per partita; con più istanze server serve una garanzia distribuita, ad esempio transazione con optimistic concurrency o lock sul record. La prima richiesta di spareggio vince secondo l'ordine di commit autorevole: non secondo l'orologio del client o l'ordine di ricezione non persistito. Retry con la stessa idempotency key restituisce l'esito già registrato senza applicare due volte la mossa.

Il Domain usa `TimeProvider` e timestamp monotoni per decidere la scadenza durante la vita dell'istanza. Il coordinatore deve chiamare `TryExpireCurrentRound()` quando processa comandi e predisporre anche una verifica server-side allo scadere della deadline, così la partita avanza anche senza nuove mosse. La scadenza e ogni comando concorrente vanno serializzati nella stessa sezione critica; vince la prima transizione valida registrata secondo l'autorità server. Il timer client è solo visuale. Se lo stato viene persistito o ricreato dopo un riavvio, il server deve mantenere una deadline autorevole e ricostruire/riconciliare il timer; il timestamp monotono di un processo non va persistito né confrontato tra processi. Notifiche realtime vengono pubblicate dopo il commit e restano non autorevoli: dopo reconnect il client ricarica una nuova `MatchView`.

### Riutilizzo e test

Un tentativo che conclude un round registra automaticamente il risultato e aggiorna lo stato della sessione all'interno di `GameSession.Guess()`; il completamento non è un'operazione pubblica separata. Anche il percorso di timeout registra il risultato prima di rendere disponibile la vista conclusiva.

Il server referenzia `NinjaHangman.Application`, che a sua volta referenzia `NinjaHangman.Domain`; nessun riferimento inverso. Il coordinatore usa una `GameSession` per partita caricata. Non aggiungere al Domain DTO applicativi/di rete, servizi di autenticazione, lock o timer hosted; il supporto Domain a snapshot/replay, se scelto, resta un contratto di stato del motore senza dipendenze infrastrutturali. I test Domain continuano a esercitare transizioni direttamente con validator fittizi e `TimeProvider` controllato; i test applicativi verificano mapping identità→`MatchPlayer`, autorizzazione, idempotenza, serializzazione concorrente e proiezioni anti-divulgazione. Test d'integrazione degli host verificano commit atomico, ripristino deadline e notifiche/reload. Il Domain attuale non è thread-safe: la serializzazione per sessione è responsabilità del coordinatore.

Il confine applicativo/server non è ancora implementato o verificabile end-to-end; l'app MAUI non usa ancora direttamente `GameSession` e non esiste il server.

La struttura proposta non equivale alla creazione del progetto: verificare soluzione, target framework e riferimenti prima di implementarla; evitare refactor massivi non necessari.

## Backend candidato
Supabase Ã¨ candidato per PostgreSQL, autenticazione e realtime. CompatibilitÃ  .NET, SDK, funzioni server e modello di sicurezza vanno verificati con un prototipo prima di fissare la dipendenza.

Operazioni server previste: creare/accettare una partita, entrare in coda casuale, impostare parola, inviare lettera, recuperare stato dopo riconnessione, abbandonare/chiudere partita. La parola segreta non deve essere disponibile con query diretta dalle tabelle client.

## Flusso di una mossa
1. Il client invia un comando con ID partita, ID univoco richiesta e lettera.
2. Il server verifica identitÃ , partecipazione, stato, turno, formato e duplicati.
3. Il server applica la regola in modo atomico e registra lo stato.
4. Il server restituisce lo stato ridotto e pubblica l'aggiornamento ai partecipanti autorizzati.
5. Il client aggiorna la UI; dopo un evento perso o reconnect, ricarica lo stato autorevole.

Le lettere provate possono essere visibili a entrambi; la parola segreta e dati che la ricostruiscano restano riservati.

## Modello dati concettuale
- **Profile:** user ID, nickname, avatar opzionale.
- **Match:** ID, modalitÃ , stato, giocatori, round corrente, timestamp e timeout.
- **Round:** partita, numero round, setter, guesser, parola protetta lato server, lettere provate, errori, stato e risultato.
- **Move:** ID/idempotency key, round, giocatore, lettera, esito, timestamp e sequenza.

Ãˆ un modello concettuale, non lo schema SQL definitivo.

## Sicurezza
- Nessuna lettura client della parola segreta.
- Ogni operazione verifica appartenenza e ruolo/turno.
- RLS e permessi database testati con utenti distinti.
- Operazioni critiche atomiche e protette da concorrenza.
- Nessuna service-role key o segreto backend nell'app.
- Rate limiting e anti-abuso definiti prima della beta pubblica.

## Realtime
Il realtime notifica i cambiamenti; la correttezza non dipende dalla consegna di ogni evento. Dopo reconnect/eventi persi il client ricarica lo stato autorevole. Prima di selezionare Broadcast/Presence o alternative, testare autenticazione canali, privacy stanza, reconnect e isolamento tra partite.

## Build
- Sviluppo primario: Visual Studio su Windows.
- Android: emulatori e device fisici.
- iOS: host macOS remoto compatibile con le versioni .NET/Xcode scelte.
- Verificare SDK, workload MAUI, target framework e firma prima della beta.

## OsservabilitÃ 
Non registrare parole segrete o contenuti sensibili nei log. Registrare solo identificatori, esiti, errori tecnici e tempi utili alla diagnosi.

## Decisioni aperte
Backend/SDK finale, autenticazione MVP, matchmaking, schema DB, gestione vocabolario, animazioni e formato asset.
