# Ninja Hangman â€” Roadmap

**Ultimo aggiornamento:** 2026-12-10  
**Milestone corrente:** M0 â€” Fondamenta e specifiche

Nessun task di implementazione parte finchÃ© decisioni e criteri di accettazione necessari non sono chiari e approvati.

## M0 â€” Fondamenta e specifiche (in corso)
- [x] Verificato lo scheletro MAUI nel repository.
- [x] Aggiunte prime bozze di visione, architettura e roadmap.
- [x] Confermare timer di 3 minuti per round, scadenza, resa e abbandono.
- [ ] Confermare errori massimi, lingue e altri casi limite ancora aperti.
- [x] Confermare il formato competitivo: quattro round alternati, punteggio e spareggio obbligatorio sul 2-2.
- [ ] Verificare build pulita della soluzione in Visual Studio.
- [ ] Confermare convenzioni branch/review.
- [ ] Definire proprietÃ  e licenza degli asset della designer.

**Uscita:** MVP approvato e ambiente riproducibile.

## M1 â€” Motore locale (non iniziata)
- [ ] Implementare dominio C# indipendente da MAUI.
- [ ] Definire stati round e transizioni valide.
- [ ] Gestire lettera, duplicati, vittoria e sconfitta.
- [ ] Gestire quattro round ordinari, alternanza dei ruoli e un punto per round vinto.
- [ ] Attivare lo spareggio sul 2-2, assegnare i ruoli in base alla prima richiesta registrata e determinare il vincitore della partita.
- [ ] Applicare un timer indipendente di 3 minuti a ogni round, avviato quando il Guesser può giocare; alla scadenza senza vittoria, concludere il round a favore del Setter e rivelare la parola a entrambi dopo la registrazione definitiva del risultato. Resa e abbandono devono concludere la partita con la sconfitta del giocatore interessato, senza registrare o assegnare punti al round interrotto.
- [ ] Specificare normalizzazione Unicode/accenti.
- [x] Validare parole inappropriate con il dizionario italiano, bloccando l'avvio se non disponibile.
- [ ] Test automatici per casi normali e limite.
- [ ] Schermata essenziale per provare il round end-to-end.

**Accettazione:** dominio senza dipendenze MAUI/rete; input invalidi/ripetuti non consumano tentativi; quattro round e punteggio deterministici; spareggio obbligatorio solo sul 2-2 con ruolo di scelta determinato dalla prima richiesta registrata; ogni round competitivo, incluso lo spareggio, ha un timer indipendente di 3 minuti che parte quando il Guesser può giocare e la cui scadenza assegna il round al Setter; resa e abbandono concludono l'intera partita a sfavore del giocatore interessato senza risultato/punto per il round interrotto. Il pattern Single Player mostra inizialmente gli estremi, maschera vocali/consonanti, rivela tutte le occorrenze di una lettera indovinata e mostra la parola completa solo alla conclusione; test verdi; prototipo Android senza regressioni.

## M2 â€” UI e identitÃ  visiva (non iniziata)
- [ ] Home con azioni principali.
- [ ] Round con slot parola, tastiera e contatore errori.
- [ ] Mostrare la parola segreta a entrambi nella schermata di round concluso, distinguendola dalla vista durante il round.
- [ ] Integrare asset autorizzati della mascotte.
- [ ] Feedback accessibile per successo, errore e fine round.
- [ ] Layout adattabile.

**Accettazione:** flusso locale usabile senza backend, testo leggibile e controlli accessibili.

## M3 â€” Backend e multiplayer (non iniziata)
- [ ] Validare backend e SDK con prototipo minimo.
- [ ] Implementare identitÃ  e autorizzazioni.
- [ ] Creare partita/round lato server.
- [ ] Applicare lato server il formato competitivo confermato, compresa la registrazione atomica della prima richiesta di spareggio.
- [ ] Rendere autorevole lato server il timer di 3 minuti per round e le scadenze; mostrare sul client il countdown senza attribuirgli autorità sull'esito.
- [ ] Proteggere la parola segreta nelle viste attive e rivelarla a entrambi solo dopo il commit definitivo del risultato del round; non generare una vista di round concluso per resa/abbandono del round interrotto.
- [ ] Mosse atomiche e idempotenti.
- [ ] Sincronizzare due client.
- [ ] Testare reconnect, eventi persi e richieste concorrenti.

**Accettazione:** due client completano una partita senza rivelazioni durante un round e senza divergenza di stato; dopo il commit del risultato entrambi ricevono la parola del round concluso. Il server determina autorevolmente la scadenza dei 3 minuti per round e il client mostra il countdown.

## M4 â€” Inviti e matchmaking (non iniziata)
- [ ] Invito tramite codice/link.
- [ ] Coda casuale e abbinamento atomico.
- [ ] Cancellazione/timeout coda.
- [ ] Gestire resa e abbandono come sconfitta dell'intera partita; definire gestione di disconnessione e riconnessione.
- [ ] Prevenire partite duplicate.

**Accettazione:** entrambe le modalitÃ  funzionano e i casi d'errore hanno esiti documentati.

## M5 â€” Beta e rilascio (non iniziata)
- [ ] Build Android di test.
- [ ] Build iOS firmata e TestFlight.
- [ ] Test su device reali.
- [ ] Checklist privacy, sicurezza, crash e rete.
- [ ] Raccolta feedback e triage bug.
- [ ] Listing store e policy.

**Accettazione:** flusso end-to-end verificato; bug bloccanti risolti; scope controllato.

## M6 â€” Dopo MVP
Solo dopo la beta: statistiche, classifiche/leghe, personalizzazioni, altre lingue, partite asincrone ed eventuali acquisti.
