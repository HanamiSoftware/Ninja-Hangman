# Ninja Hangman — Design visivo e asset

**Stato:** concept iniziale — da trasformare in specifiche e asset di produzione  
**Prodotto:** Ninja Hangman  
**Piattaforma iniziale:** Android (MAUI); prevedere coerenza e riuso per iOS.

## 1. Direzione artistica

Ninja Hangman adotta uno stile cartoon, colorato, amichevole e immediatamente riconoscibile. Il riferimento principale è il personaggio Ninja fornito da Francesco: cappello giallo, maschera bianca, abito rosso/nero e katana. Il concept allegato/associato a questo documento è una tavola esplorativa, non un set di asset definitivi.

**Vincolo di coerenza:** non ridisegnare liberamente la mascotte a ogni asset. Mantenere silhouette, cappello, maschera, colori, proporzioni e dettagli distintivi del riferimento originale. Le nuove pose ed espressioni devono sembrare variazioni dello stesso personaggio.

L'ispirazione è il linguaggio visivo cartoon dei giochi mobile moderni (es. personaggi espressivi, forme morbide, feedback visivi chiari), senza copiare personaggi, loghi o elementi proprietari di altri prodotti.

## 2. Identità e palette

La palette iniziale di riferimento è:
- Giallo caldo per il cappello e gli accenti.
- Rosso/corallo per abito, callout e azioni principali.
- Nero/carbone per maschera, dettagli e contrasto.
- Avorio/crema per superfici chiare e fondi.
- Rosa sakura come colore secondario decorativo.
- Verde per feedback positivi e vittoria.

I colori esatti, i token, i contrasti e gli stati accessibili dovranno essere definiti e verificati nel Design System prima della UI finale. Non campionare i colori dalla tavola concept come valori definitivi.

## 3. Mascotte e stati

Preparare asset coerenti della mascotte:
- Neutro / in attesa.
- Concentrato / durante la partita.
- Sorpreso o preoccupato dopo un errore.
- Felice / vittoria.
- Sconfitto / sei errori.
- Pose aggiuntive per onboarding, schermata iniziale e suggerimenti, se necessari.

Le espressioni devono essere leggibili anche a dimensioni ridotte. Preferire asset separati con sfondo trasparente e margini coerenti.

## 4. Progressione visiva dei sei errori

La UI visualizza una progressione illustrata sincronizzata con il numero di errori comunicato dal Domain. Il Domain resta l'unica fonte della logica: la UI non calcola né modifica le regole.

Progressione proposta:
1. Primo errore: palo verticale.
2. Secondo errore: trave superiore e supporto.
3. Terzo errore: corda.
4. Quarto errore: testa del personaggio.
5. Quinto errore: corpo.
6. Sesto errore: arti / scena conclusiva di sconfitta.

La resa deve restare cartoon e non cruenta. Verificare la leggibilità e la coerenza della progressione con il personaggio. La tavola concept è indicativa: non è vincolante nei dettagli anatomici o nella rappresentazione del personaggio appeso. Valutare una soluzione comica e non violenta che conservi la metafora dei sei errori.

## 5. Asset da produrre

### Branding e avvio
- [ ] Logo principale Ninja Hangman (orizzontale e compatto).
- [ ] Simbolo/app icon dedicato, leggibile a piccole dimensioni.
- [ ] Icona Android adattiva: foreground e background separati, safe area rispettata.
- [ ] Splash screen Android con logo/mascotte e composizione adatta alle linee guida Android/MAUI.
- [ ] Varianti necessarie per tema chiaro/scuro, se previste.

### Mascotte e gameplay
- [ ] Mascotte neutra in PNG trasparente.
- [ ] Set di espressioni e pose.
- [ ] Sei livelli della progressione del patibolo, preferibilmente come livelli cumulativi o componenti separati.
- [ ] Illustrazione vittoria.
- [ ] Illustrazione sconfitta.
- [ ] Eventuali micro-animazioni (vittoria, errore, transizione di stato).

### Interfaccia
- [ ] Icone e stati dei pulsanti.
- [ ] Tastiera: normale, premuto, lettera corretta, lettera errata, disabilitato.
- [ ] Indicatori errori e timer.
- [ ] Elementi per schermata iniziale, partita, risultato e nuova partita.
- [ ] Eventuali illustrazioni per onboarding e schermate vuote.

## 6. Requisiti tecnici di consegna

- Preferire SVG per loghi e icone vettoriali, quando supportato e utile.
- Usare PNG trasparente per mascotte e illustrazioni raster.
- Consegnare sorgenti modificabili quando possibile, oltre agli export finali.
- Definire dimensioni, densità e safe area per Android; evitare di incorporare testo nei raster quando il testo può essere reso dalla UI.
- Nominare gli asset in modo stabile e descrittivo; mantenere varianti e stati organizzati.
- Ottimizzare peso e dimensioni senza degradare la qualità.
- Verificare gli asset su più densità e dimensioni schermo.
- Non aggiungere pacchetti o dipendenze solo per visualizzare gli asset senza approvazione.

## 7. Integrazione MAUI

Ninja Coder dovrà integrare gli asset tramite le risorse MAUI appropriate, mantenendo separati:
- contenuti grafici (asset);
- layout e componenti UI;
- stato di gioco e regole, che restano nel Domain.

La UI mostra il livello grafico corrispondente allo stato Domain. Le animazioni non devono alterare timer, conteggio errori o risultato della partita.

## 8. Criteri di accettazione

- La mascotte resta riconoscibile e coerente con il riferimento originale.
- Logo, icona e splash screen sono leggibili e appropriati per Android.
- La progressione mostra esattamente il livello corrispondente agli errori (0–6).
- Vittoria e sconfitta hanno feedback distinti e comprensibili.
- L'interfaccia resta leggibile su schermi piccoli e grandi.
- Nessuna logica di gioco viene duplicata nella UI.
- Gli asset finali sono documentati, ottimizzati e organizzati.

## 9. Prossime attività

1. Confermare la mascotte originale come riferimento canonico.
2. Rifinire la tavola concept e produrre asset singoli, non solo una tavola composita.
3. Approvare palette, tipografia e regole di composizione.
4. Produrre logo, icona Android e splash screen.
5. Produrre gli stati della mascotte e i sei livelli di gameplay.
6. Integrare gli asset in MAUI e verificare su emulatore/dispositivo.

---

**Nota:** il concept iniziale serve a fissare la direzione artistica. Non deve essere usato direttamente come sprite sheet o come unica immagine di produzione dell'app.
