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

## Regole da confermare
- Lingue al lancio: italiano oppure italiano e inglese.
- Lunghezza minima/massima della parola.
- Numero massimo di errori per round.
- Timer assente oppure tempo per lettera/turno.
- Trattamento di accenti, spazi, apostrofi, trattini e caratteri non alfabetici.
- Parole offensive, nomi propri e parole improprie.
- Abbandono, timeout e perdita connessione.
- Se la parola può essere cambiata prima del round.

## Requisiti funzionali MVP
- **FR-01 Avvio partita:** sfida con amico o casuale.
- **FR-02 Creazione parola:** il giocatore imposta la parola; il server applica la validazione autorevole.
- **FR-03 Tentativi:** una lettera valida per tentativo; lettere già provate non consumano tentativi.
- **FR-04 Stato round:** mostrare slot parola, lettere provate, errori rimasti e stato partita.
- **FR-05 Risultato round:** terminazione deterministica per vittoria o esaurimento errori.
- **FR-06 Round alternati:** giocare quattro round ordinari alternando i ruoli; ciascun giocatore sceglie due parole e indovina le altre due.
- **FR-07 Stato condiviso:** entrambi i client ricevono aggiornamenti e vedono lo stato autorevole.
- **FR-08 Recupero:** dopo disconnessione temporanea, ricaricare lo stato senza duplicare mosse.
- **FR-09 Autorizzazione:** leggere/modificare solo partite per cui l'utente è autorizzato.
- **FR-10 Punteggio e spareggio:** assegnare un punto al vincitore di ciascun round ordinario. Dopo quattro round, il punteggio 2-2 attiva uno spareggio obbligatorio e non rifiutabile. Entrambi i client mostrano «Chiedi spareggio»; la prima richiesta registrata assegna al richiedente il ruolo di chi sceglie la parola, mentre l'altro la indovina. Il vincitore dello spareggio vince la partita. Se non c'è parità, vince chi ha più punti dopo i quattro round.

## Requisiti non funzionali
- La parola segreta non viene inviata all'avversario prima della fine del round.
- Il server valida le mosse, conta gli errori e determina il risultato.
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
- Riconnessione e abbandono hanno esiti definiti.
- Test automatici del motore e dei flussi server passano.
- Verifica su Android e iOS reali.
- Sicurezza e autorizzazioni verificate prima di invitare utenti esterni.
