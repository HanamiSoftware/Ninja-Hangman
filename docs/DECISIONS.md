# Ninja Hangman â€” Registro decisioni

Le proposte non sono decisioni approvate finchÃ© il proprietario non le conferma.

## Decisioni confermate

### D-001 â€” Nome
- **Decisione:** Ninja Hangman.
- **Stato:** confermata.

### D-002 â€” Piattaforme
- **Decisione:** Android e iOS.
- **Stato:** confermata.

### D-003 â€” Framework
- **Decisione:** C# e .NET MAUI.
- **Stato:** confermata.

### D-004 â€” ModalitÃ  multiplayer
- **Decisione:** tempo reale; sfida con amici e avversario casuale previsti per MVP.
- **Stato:** confermata.

### D-005 â€” Direzione visiva
- **Decisione:** cartoon tenero con mascotte ninja rossa, nera e bianca basata sulla reference della designer fornita dal proprietario.
- **Stato:** direzione confermata; asset e animazioni ancora da definire.

### D-006 â€” Backend candidato
- **Decisione:** valutare Supabase per database, autenticazione e realtime.
- **Stato:** proposta, non scelta definitiva; richiede prototipo tecnico.

### D-007 â€” Round
- **Decisione proposta:** due round alternati; ogni giocatore imposta una parola e prova a indovinare quella dell'avversario.
- **Stato:** proposta superata da D-008; non era stata approvata.

### D-008 â€” Formato competitivo e spareggio
 - **Decisione:** la partita prevede quattro round ordinari con alternanza dei ruoli; ogni giocatore sceglie due parole. Il vincitore di ciascun round assegna un punto al proprio giocatore. Se dopo i quattro round il punteggio è 2-2, si attiva uno spareggio obbligatorio e non rifiutabile. Entrambi i giocatori visualizzano «Chiedi spareggio»; la prima richiesta registrata determina chi sceglie la parola dello spareggio, che l'altro giocatore deve indovinare. Il vincitore dello spareggio vince la partita. In assenza di parità, vince la partita chi ha più punti dopo i quattro round.
 - **Stato:** confermata dal proprietario; sostituisce la proposta D-007.
 - **Conseguenze:** il motore deve gestire quattro round ordinari, punteggio individuale, attivazione automatica dello spareggio sul 2-2 e assegnazione deterministica del ruolo nello spareggio in base all'ordine di registrazione delle richieste. Lo spareggio non può essere rifiutato né omesso.

### D-009 — Timer, scadenza e abbandono
- **Data:** 2026-12-11.
- **Decisione:** ogni round, inclusi quelli di spareggio, ha un timer indipendente di 3 minuti. Il timer parte quando il Guesser può iniziare a giocare e si azzera all'avvio di ogni nuovo round. Se il tempo scade prima che il Guesser indovini la parola, il Guesser perde quel round e il punto è assegnato al Setter secondo le regole di punteggio della partita. Resa e abbandono comportano invece la sconfitta dell'intera partita. Nel multiplayer futuro il server è autorevole sulla scadenza; il client visualizza il countdown.
- **Stato:** confermata dal proprietario.
- **Conseguenze:** il dominio deve rappresentare il limite temporale e la perdita del round per scadenza senza confonderla con la resa o l'abbandono della partita. Il countdown client è una visualizzazione; non decide l'esito. Il server deve determinare autorevolmente scadenza e risultato nel multiplayer.

### D-010 — Rivelazione della parola a round concluso
- **Data:** 2026-12-11.
- **Contesto:** durante il round la parola segreta deve restare nascosta al Guesser; dopo la conclusione autorevole del round, la rivelazione rende trasparente l'esito, incluso il timeout previsto da D-009.
- **Alternative considerate:** mantenere la parola segreta anche dopo il round; rivelarla al timeout ma non agli altri esiti; rivelarla per ogni round concluso con risultato registrato. È scelta la terza alternativa.
- **Decisione:** per l'MVP, dopo che il server ha registrato definitivamente il risultato di un round, entrambi i giocatori possono ricevere una `RoundCompletedView` che include la parola segreta. Durante il round entrambi ricevono soltanto una `PlayerGameView` priva della parola e di dati che permettano di ricostruirla. Il timeout conclude il round, assegna la sconfitta al Guesser e il punto al Setter, poi consente la rivelazione e la prosecuzione della partita secondo D-008. Resa e abbandono restano distinti: concludono immediatamente l'intera partita a favore dell'avversario, non registrano un risultato o punto per il round interrotto e preservano i risultati e i punteggi già registrati; non producono quindi una `RoundCompletedView` per quel round.
- **Stato:** confermata dal proprietario.
- **Conseguenze:** la vista attiva e quella conclusiva devono essere contratti distinti; la vista contenente la parola può essere costruita o pubblicata solo dopo il commit autorevole del risultato. D-009 resta invariata quanto a durata, scadenza e assegnazione del punto; D-008 resta invariata quanto a formato, punteggi e spareggio.

## Decisioni aperte
- errori massimi;
- lingue;
- lunghezza e normalizzazione parole;
- gestione della disconnessione e riconnessione;
- autenticazione richiesta per avviare partite;
- backend/SDK finali;
- licenza del repository e degli asset.

## Regola di manutenzione
Ogni decisione sostanziale registra ID, data, contesto, alternative, decisione e conseguenze. Le decisioni superate sono marcate come tali anzichÃ© cancellate senza traccia.
