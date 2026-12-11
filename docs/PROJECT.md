# Ninja Hangman â€” Visione e requisiti MVP

**Stato:** bozza iniziale; formato competitivo confermato, altre decisioni MVP ancora aperte  
**Piattaforme:** Android e iOS  
**Client:** C# / .NET MAUI  
**ModalitÃ  MVP:** multiplayer in tempo reale  
**IdentitÃ  visiva:** mascotte ninja originale fornita dal proprietario del progetto

## Obiettivo
Realizzare un gioco mobile multiplayer di parole, immediato da capire e con una direzione artistica cartoon riconoscibile. Due giocatori affrontano round alternati: ciascuno sceglie una parola che l'altro deve indovinare.

## ModalitÃ  MVP
- **Sfida con un amico:** creare una stanza e condividere un codice o link d'invito.
- **Sfida casuale:** entrare in coda ed essere abbinati a un giocatore disponibile.
- Le partite sono in tempo reale; le partite asincrone sono fuori scope.

## Flusso di partita
1. Un giocatore crea o accetta una sfida.
2. La partita attende entrambi i giocatori.
3. La partita comprende quattro round ordinari; in ogni round un giocatore imposta una parola segreta e l'altro prova a indovinarla.
4. I ruoli si alternano: ciascun giocatore imposta due parole e prova a indovinarne due.
5. Ogni round assegna un punto al giocatore che lo vince. Dopo quattro round, vince chi ha più punti, salvo parità 2-2.
6. Sul 2-2 si attiva lo spareggio obbligatorio e non rifiutabile. Entrambi visualizzano «Chiedi spareggio»; la prima richiesta registrata stabilisce chi sceglie la parola, mentre l'altro deve indovinarla.
7. Il vincitore dello spareggio vince la partita; il server determina e comunica il risultato finale.

## Modalità Single Player
La modalità locale Single Player usa un pattern prodotto dal Domain e non espone la parola segreta mentre la partita è attiva. Le parole valide hanno almeno quattro lettere secondo i limiti del Domain. La prima e l'ultima lettera sono visibili fin dall'inizio; le vocali nascoste sono mostrate come `+` e le consonanti nascoste come `-`. Una lettera indovinata rivela tutte le sue occorrenze, preservando gli accenti e la grafia originale. Una lettera già visibile non può essere richiesta nuovamente. Sei errori concludono la partita con una sconfitta; il timer è di tre minuti. Alla conclusione, per vittoria, errori o scadenza, la parola completa viene mostrata.

Queste regole riguardano esclusivamente la modalità Single Player e non modificano le regole della partita competitiva D-008/D-009.

## Regole ancora da confermare
- Lingue al lancio: italiano oppure italiano e inglese.
- Lunghezza minima/massima della parola.
- Numero massimo di errori per round.
- Trattamento di accenti, spazi, apostrofi, trattini e caratteri non alfabetici.
- Parole offensive, nomi propri e parole improprie.
- Gestione della disconnessione e riconnessione.
- Se la parola può essere cambiata prima del round.

## Requisiti funzionali MVP
- **FR-01 Avvio partita:** sfida con amico o casuale.
- **FR-02 Creazione parola:** il giocatore imposta la parola; il server applica la validazione autorevole.
- **FR-03 Tentativi:** una lettera valida per tentativo; lettere già provate non consumano tentativi.
- **FR-04 Stato round:** mostrare slot parola, lettere provate, errori rimasti e stato partita.
- **FR-05 Risultato round:** terminazione deterministica per vittoria, esaurimento errori o scadenza del timer; la scadenza senza parola indovinata assegna il round al Setter. Dopo che il risultato è registrato definitivamente dal server, entrambi i giocatori vedono la parola segreta del round concluso. La resa o l'abbandono non costituiscono un risultato del round interrotto e non ne attivano la rivelazione.
- **FR-06 Round alternati:** giocare quattro round ordinari alternando i ruoli; ciascun giocatore sceglie due parole e indovina le altre due.
- **FR-07 Stato condiviso:** entrambi i client ricevono aggiornamenti e vedono lo stato autorevole.
- **FR-08 Recupero:** dopo disconnessione temporanea, ricaricare lo stato senza duplicare mosse.
- **FR-09 Autorizzazione:** leggere/modificare solo partite per cui l'utente è autorizzato.
- **FR-10 Punteggio e spareggio:** assegnare un punto al vincitore di ciascun round ordinario. Dopo quattro round, il punteggio 2-2 attiva uno spareggio obbligatorio e non rifiutabile. Entrambi i client mostrano «Chiedi spareggio»; la prima richiesta registrata assegna al richiedente il ruolo di chi sceglie la parola, mentre l'altro la indovina. Il vincitore dello spareggio vince la partita. Se non c'è parità, vince chi ha più punti dopo i quattro round.
- **FR-11 Timer round:** ogni round dura 3 minuti, inclusi gli spareggi. Il timer parte quando il Guesser può iniziare a giocare e si azzera per ogni nuovo round. Se scade senza che il Guesser abbia indovinato, il round termina, il Guesser perde e il punto va al Setter; dopo la registrazione definitiva del risultato, la parola viene rivelata a entrambi e la partita prosegue normalmente se non è terminata.
- **FR-12 Resa e abbandono:** la resa («Mi Arrendo») o l'abbandono di un giocatore determinano la sua sconfitta immediata nell'intera partita e la vittoria dell'avversario, non soltanto nel round corrente. Non assegnano punto né registrano risultato per il round interrotto; i risultati e punteggi precedenti restano invariati.

## Requisiti non funzionali
- La parola segreta non viene inviata in alcuna vista di partita attiva. Dopo la registrazione definitiva di un risultato di round, viene rivelata a entrambi i giocatori nella vista conclusiva; resa/abbandono non generano un risultato del round interrotto e non ne rivelano la parola.
- Il server valida le mosse, conta gli errori e determina il risultato.
- Il server è autorevole sulla scadenza del timer; il countdown mostrato dal client è indicativo e non determina l'esito.
- Il server registra in modo autorevole l'ordine delle richieste di spareggio e assegna coerentemente i ruoli; richieste concorrenti non devono produrre assegnazioni divergenti.
- Le richieste sono idempotenti o hanno un ID univoco per evitare duplicazioni.
- Nessuna credenziale backend privata nel client.
- Errori di rete comunicati in modo comprensibile.
- UI adattabile a differenti schermi e aree sicure.
- Motore testabile senza avviare MAUI né connettersi al backend.

## Criteri di uscita MVP
- Due dispositivi completano i quattro round ordinari e, in caso di 2-2, lo spareggio obbligatorio; il risultato della partita corrisponde al punteggio e all'esito dello spareggio.
- Modalità amico e casuale funzionanti.
- Tentativi invalidi/ripetuti non alterano lo stato.
- Parola segreta non esposta all'avversario.
- Ogni round, incluso lo spareggio, termina dopo al massimo 3 minuti se il Guesser non ha indovinato; il timer riparte da zero a ogni round. Il timeout assegna il punto al Setter e, solo dopo la registrazione definitiva del risultato, entrambi vedono la parola nella vista conclusiva. Resa e abbandono concludono l'intera partita a sfavore del giocatore interessato senza risultato/punto per il round interrotto e preservando risultati e punteggi precedenti. Il server decide autorevolmente scadenza e registrazione; il client mostra il countdown e recupera lo stato senza duplicare mosse.
- Test automatici del motore e dei flussi server passano.
- Verifica su Android e iOS reali.
- Sicurezza e autorizzazioni verificate prima di invitare utenti esterni.
