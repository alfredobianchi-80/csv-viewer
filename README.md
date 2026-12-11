# Visualizzatore CSV (VB.NET – .NET Framework 4.8)

Applicazione Windows Forms per visualizzare il contenuto di file CSV (separatore `;` o `,`)
in tabella e in forma grafica, con ordinamenti e filtri.

## Requisiti

- Visual Studio 2019 o 2022 con il carico di lavoro **Sviluppo per desktop .NET**
- .NET Framework 4.8 (Developer Pack incluso in Visual Studio)
- Nessun pacchetto NuGet: il grafico usa `System.Windows.Forms.DataVisualization`, incluso nel Framework

## Avvio

1. Aprire `CsvViewer.sln` in Visual Studio.
2. Premere **F5**.
3. Aprire uno dei file nella cartella `Esempi` (vengono copiati anche accanto all'eseguibile).

## Funzionalità

| Area | Cosa fa |
|---|---|
| **Lettura** | Rileva separatore (`;` / `,`) e codifica (UTF-8, con o senza BOM, oppure ANSI Windows-1252). Si possono anche forzare dalla barra strumenti. Gestisce campi tra virgolette, virgolette raddoppiate (`""`) e a capo dentro i campi. Il file si può aprire anche se è già aperto in Excel. |
| **Tipi di colonna** | Riconosce numeri interi, decimali (`1.234,56` oppure `1,234.56`) e date (`31/12/2024`, `2024-12-31`, con o senza ora). Valori con zeri iniziali (CAP, matricole, codici) restano testo. Si può disattivare con "Riconosci numeri e date". |
| **Ordinamento** | Clic sull'intestazione per ordinare (clic di nuovo per invertire). **Ctrl+clic** aggiunge colonne all'ordinamento: la priorità è indicata con `[1]`, `[2]`… |
| **Filtri** | Nel pannello "Ricerca e filtri": "Filtra in tutte le colonne" (ricerca libera che nasconde le righe senza corrispondenze), poi filtri per colonna (contiene, uguale, maggiore, minore, vuoto…) da combinare in AND oppure OR; *Elimina sel.* toglie il filtro selezionato, *Svuota* tutti i filtri e la ricerca. Con il tasto destro su una cella: *Mostra solo questo valore* / *Escludi questo valore*. |
| **Grafico** | Istogramma, barre, linee, area, torta, ciambella, dispersione. Si sceglie la colonna delle categorie (asse X), una o più colonne di valori e l'aggregazione (somma, media, conteggio, minimo, massimo). Il grafico usa sempre le righe filtrate e si può salvare in PNG. |
| **Trova nella tabella** | Casella "Trova nella tabella" in fondo al pannello "Ricerca e filtri" (Ctrl+Maiusc+F, che riapre il pannello se è nascosto): il testo cercato viene **evidenziato in giallo** in tutte le celle che lo contengono, senza nascondere righe. Il contatore mostra quante celle sono state trovate. **Primo** (Maiusc+F3) seleziona la prima cella trovata dall'alto; **Successivo** (F3 o Invio nella casella) seleziona la successiva rispetto alla cella corrente, riga per riga, e dopo l'ultima riparte dall'inizio. La cella del risultato corrente è evidenziata in arancione. La ricerca non distingue maiuscole e minuscole, considera il testo come appare a video (es. "1.234,50") e agisce sulle righe visibili, quindi si combina con i filtri. Esc svuota la ricerca. |
| **Pannello filtri** | Il pannello "Ricerca e filtri" e la tabella sono separati da un divisore trascinabile. *Visualizza > Ricerca e filtri* (Ctrl+F) o il pulsante "Ricerca e filtri" nascondono il pannello per lasciare più spazio alla tabella; F3 e Maiusc+F3 funzionano anche a pannello nascosto. I filtri attivi restano applicati, e la barra di stato lo segnala. |
| **Modifica dei dati** | Disattivata all'apertura. Si abilita con *Modifica > Abilita modifica dei dati* (Ctrl+E) o con il pulsante "Modifica dati": doppio clic o F2 su una cella per modificarla, riga vuota in fondo per aggiungere, selezione della riga (intestazione a sinistra) + Canc per eliminare. I valori sono controllati in base al tipo di colonna. *File > Salva* (Ctrl+S) riscrive il file mantenendo separatore, codifica, BOM, intestazione, formato delle date e separatore delle migliaia: un file salvato senza modifiche resta identico all'originale. *Salva con nome* crea una copia; *Modifica > Annulla tutte le modifiche* torna all'ultimo salvataggio. Chiudendo o aprendo un altro file con modifiche in sospeso viene chiesto se salvare. |
| **Rinomina colonne** | Tasto destro sull'intestazione > *Rinomina colonna...*, oppure *Modifica > Rinomina colonna selezionata* (Ctrl+R). Richiede la modifica abilitata (se non lo è, viene proposto di abilitarla); i nomi duplicati non sono ammessi. Il nuovo nome viene scritto nel file al salvataggio e si annulla con *Annulla tutte le modifiche*. Se il file non aveva intestazione, salvando viene aggiunta. |
| **File recenti** | *File > File recenti* elenca gli ultimi file aperti (il più recente in cima); selezionandone uno viene aperto. Se un file non esiste più, viene proposto di toglierlo dall'elenco. *Svuota elenco* lo cancella. Il numero di file ricordati (predefinito 10, da 1 a 50) si imposta in *Strumenti > Opzioni*. |
| **Esportazione** | *File > Esporta righe visibili in CSV...* oppure *in Excel...* (Ctrl+L, o il pulsante "to Excel..." della barra strumenti) salvano le righe visibili, con filtri e ordinamento applicati e le colonne nell'ordine mostrato. Per il CSV si sceglie il separatore (punto e virgola, virgola, tabulazione, barra verticale o un altro carattere); viene proposto quello del file aperto e i valori che contengono il separatore vengono racchiusi tra virgolette. Il file Excel (.xlsx) contiene i dati formattati come **tabella Excel** (stile, pulsanti di filtro, intestazione bloccata) con numeri e date come valori veri. Non servono né Excel né librerie aggiuntive. |

Il file si può aprire anche trascinandolo nella finestra, oppure passandolo come argomento
all'eseguibile (così funziona "Apri con…" di Windows).

## Struttura del progetto

```
CsvViewer.sln
CsvViewer/
├── Core/                     Logica senza interfaccia (riutilizzabile e testabile)
│   ├── CsvOptions.vb         Opzioni di lettura e risultato del caricamento
│   ├── CsvFileReader.vb      Parser CSV, rilevamento di separatore, codifica e tipi
│   ├── CsvFileWriter.vb      Esportazione CSV
│   ├── NumberFormatStyle.vb  Lettura dei numeri in formato italiano o anglosassone
│   ├── DateParser.vb         Formati di data riconosciuti
│   ├── ColumnMetadata.vb     Tipo logico e formato di ogni colonna
│   ├── FilterCondition.vb    Modello di un filtro e operatori disponibili
│   ├── FilterBuilder.vb      Traduzione dei filtri in espressioni per DataView.RowFilter
│   ├── ChartDataBuilder.vb   Preparazione e aggregazione dei dati per il grafico
│   ├── RecentFilesList.vb    Elenco dei file recenti (senza duplicati, con limite massimo)
│   └── XlsxTableWriter.vb    Esportazione in Excel (.xlsx) come tabella, senza librerie esterne
├── MainForm.vb               Codice della finestra (eventi e interfaccia)
├── MainForm.Designer.vb      Layout, modificabile dalla finestra di progettazione di VS
├── RenameColumnForm.vb       Finestra per rinominare una colonna (anche questa modificabile nel designer)
├── ExportCsvForm.vb          Scelta del separatore per l'esportazione CSV
├── OptionsForm.vb            Opzioni del programma (numero di file recenti)
├── CsvViewer.ico             Icona del programma (16-256 px), usata da eseguibile e finestra
├── Icona/                    Sorgenti SVG dell'icona (versione normale e semplificata per 16-24 px)
├── ListItems.vb              Elemento "colonna" per ComboBox e ListBox
├── My Project/               File standard del progetto (Application, Resources, Settings)
└── Esempi/                   File CSV di prova
```

### Scelte tecniche utili per la manutenzione

- Le colonne della `DataTable` hanno nomi tecnici neutri (`c0`, `c1`…), mentre l'intestazione originale
  sta in `DataColumn.Caption`. Così intestazioni con virgole, parentesi quadre o apici non rompono
  mai le espressioni di filtro e ordinamento.
- Filtri e ordinamenti usano `DataView.RowFilter` e `DataView.Sort`. Il grafico e l'esportazione leggono
  la stessa `DataView`, quindi rispecchiano sempre quello che si vede a video.
- Il caricamento gira in background (`Async`/`Await` + `Task.Run`), così l'interfaccia non si blocca
  sui file grandi.
- `Option Strict On` attivo su tutto il progetto.

### Modifica dell'interfaccia con la finestra di progettazione

Tutto il layout è in `MainForm.Designer.vb` e si modifica dalla finestra di progettazione di Visual Studio
(doppio clic su `MainForm.vb` in Esplora soluzioni). Anche le voci delle caselle a discesa fisse
(separatore, codifica, operatori di filtro, combinazione dei filtri, tipo di grafico, aggregazione) sono
definite lì, nella proprietà **Items**. La voce in posizione N corrisponde al valore N dell'enum indicato
nel commento in testa a `MainForm.vb`. Se aggiungi o riordini voci, aggiorna l'enum o l'array nello stesso
ordine: in Debug un controllo all'avvio segnala eventuali differenze.

### Impostazioni del programma

Le preferenze sono impostazioni utente di .NET (`My.Settings`, definite in *Proprietà progetto > Impostazioni*):

| Impostazione | Tipo | Uso |
|---|---|---|
| `MaxRecentFiles` | Integer (predefinito 10) | Numero di file recenti da ricordare; modificabile da *Strumenti > Opzioni* |
| `RecentFiles` | StringCollection | Elenco dei file recenti, aggiornato automaticamente |

Il valore iniziale di `MaxRecentFiles` per tutti gli utenti si può cambiare anche nel file `CsvViewer.exe.config` accanto all'eseguibile.
Le scelte di ciascun utente vengono salvate da .NET in `%LOCALAPPDATA%\CsvViewer\...\user.config`.

### Storico delle modifiche (git)

La cartella del progetto è un repository git **locale** (nessun server remoto). Ogni intervento è un commit,
e le modifiche fatte a mano in Visual Studio vengono salvate in commit separati. Lo storico si consulta da
*Git > Visualizza cronologia* in Visual Studio, oppure con `git log`. `.gitignore` esclude i file generati
(`bin`, `obj`, `.vs`, `*.suo`); `.gitattributes` gestisce gli a capo di Windows.

### Icona

L'icona è `CsvViewer.ico`: è impostata come icona dell'applicazione (*Proprietà progetto > Applicazione > Icona*)
e come proprietà `Icon` di `MainForm` nella finestra di progettazione. I disegni originali sono in `Icona/`:
`icona.svg` per le dimensioni da 32 px in su, `icona_piccola.svg` (tratti più spessi) per 16-24 px.
Per modificarla, cambiare gli SVG, rigenerare il file .ico con qualunque editor di icone e reimpostarlo nelle due proprietà.

### Estensioni tipiche

- **Nuovo formato di data**: aggiungerlo all'array `Formats` in `Core/DateParser.vb`.
- **Nuovo operatore di filtro**: aggiungerlo all'enum `FilterOperator` e alla sua etichetta in `FilterCondition.vb`,
  poi all'espressione corrispondente in `FilterBuilder.BuildCondition`; infine aggiungere la voce in
  `cboFilterOperator.Items` nel designer, nella stessa posizione.
- **Nuova aggregazione**: enum `AggregationKind` e metodo `Accumulator.Result` in `ChartDataBuilder.vb`, più la
  voce in `cboAggregation.Items`.
- **Nuovo tipo di grafico**: voce in `cboChartType.Items` nel designer e valore corrispondente nell'array
  `ChartTypeValues` in `MainForm.vb`.

## Limiti noti

- Il file viene caricato interamente in memoria: va bene fino a qualche centinaio di migliaia di righe.
- Il separatore di tabulazione non è previsto (il rilevamento considera solo `;` e `,`).
- Se si modifica una riga mentre è attivo un filtro o un ordinamento, la riga si sposta o sparisce dalla vista
  quando il nuovo valore non soddisfa più il filtro (i dati restano comunque nella tabella e vengono salvati).
- L'esportazione Excel è limitata a 1.048.576 righe (limite di un foglio Excel).
- Il salvataggio rimuove eventuali simboli di valuta (es. "€ 1.234,00") dalle colonne riconosciute come numeriche.
