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

## Decisioni aperte
- timer per tentativo;
- errori massimi;
- lingue;
- lunghezza e normalizzazione parole;
- timeout/disconnessione/abbandono;
- autenticazione richiesta per avviare partite;
- backend/SDK finali;
- licenza del repository e degli asset.

## Regola di manutenzione
Ogni decisione sostanziale registra ID, data, contesto, alternative, decisione e conseguenze. Le decisioni superate sono marcate come tali anzichÃ© cancellate senza traccia.
