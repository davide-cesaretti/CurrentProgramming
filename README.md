# Progetto di sviluppo software con C#, programmazione concorrente e AI

## 1. Obiettivo del progetto

Realizzare un'applicazione software in C# utilizzando .NET 10 e un'interfaccia Console, partendo da un'idea progettuale e arrivando a un prodotto funzionante.

Il progetto dovrà affrontare problematiche legate a uno o più dei seguenti argomenti:

- Programmazione concorrente.
- Programmazione asincrona.
- Programmazione parallela.
- Gestione dei thread e dei task.
- Sincronizzazione e accesso alle risorse condivise.
- Comunicazione tra produttori e consumatori.
- Gestione degli errori e dei timeout.

Lo sviluppo dovrà essere effettuato con il supporto di un agente AI, ad esempio Claude Code, OpenAI Codex, Antigravity.

L'AI potrà essere utilizzata per:

- Analizzare il problema e definire i requisiti.
- Proporre un'architettura software.
- Generare classi, metodi e strutture dati.
- Implementare funzionalità.
- Individuare e correggere errori.
- Analizzare le prestazioni.
- Produrre documentazione tecnica.


---

**Attenzione: l'utilizzo dell'AI non sostituisce la comprensione del codice. Ogni componente sviluppato deve essere compreso, verificato e giustificato. Non sarà sufficiente presentare un'applicazione funzionante se non si è in grado di spiegare come funziona.**

---

## 2. Scelta del progetto

Gli studenti possono scegliere una delle seguenti possibilità:

1. Sviluppare un'applicazione a partire da una delle proposte del docente.
2. Modificare e ampliare una delle proposte.
3. Proporre autonomamente un'applicazione originale, concordandola con il docente.

**Non è necessario realizzare un'applicazione complessa dal punto di vista funzionale. È preferibile un progetto relativamente circoscritto che permetta di approfondire realmente i meccanismi di concorrenza, asincronia e parallelismo.**

---

### Proposte progettuali

#### 1. Factory Monitoring

Simulatore di un impianto industriale nel quale più macchinari generano continuamente misure e segnalazioni.

- Sensori simulati concorrenti.
- Raccolta ed elaborazione degli eventi.
- Rilevamento delle anomalie.
- Analisi delle misurazioni storiche con relativa dashboard.


#### 2. Hospital Flow

Simulatore di un pronto soccorso nel quale arrivano richieste con priorità differenti e un numero limitato di operatori le gestisce.

- Code concorrenti (pazienti).
- Gestione delle priorità (pazienti con malattie/problemi gravi).
- Risorse limitate (medici, infermieri).
- Analisi dei tempi di attesa (starvation, produttori/consumatori, async).


#### 3. Smart Warehouse (Smarthouse flashback)

Centro logistico simulato nel quale pacchi provenienti da diversi ingressi vengono smistati da operatori e postazioni, simil Amazon.

- Produttori e consumatori.
- Buffer limitati.
- Semafori e sincronizzazione.
- Deadlock e starvation.

#### 4. Financial Data Analyzer

Applicazione che elabora grandi quantità di dati finanziari simulati o provenienti da file o dataset pubblici.

- Caricamento asincrono dei dati.
- Elaborazioni concorrenti.
- Calcolo parallelo di indicatori.
- Confronto tra elaborazione sequenziale e parallela.

---

### Progetto autonomo

Gli studenti possono proporre un'applicazione completamente diversa. L'unico vincolo è che il problema scelto permetta di applicare concretamente gli argomenti del corso.

---

## 3. Requisiti tecnologici e vincoli

Tutti i progetti dovranno rispettare i seguenti vincoli:

| Elemento | Requisito |
| --- | --- |
| Linguaggio | C# |
| Framework | .NET 10 |
| Tipologia | Applicazione Console |
| IDE | Visual Studio, VS Code o Rider |
| Versionamento | Git |
| Repository | GitHub |
| AI | Claude Code, OpenAI Codex, Antigravity |
| Interfaccia | Menu e output testuale |
| Database | Facoltativo |
| Servizi esterni | Facoltativi |

Non è necessario sviluppare un'interfaccia grafica, un sito web o un'applicazione mobile. L'applicazione deve essere avviabile da terminale e deve consentire all'utente di interagire con il sistema attraverso un menu testuale.

---

## 4. Requisiti di programmazione

Ogni progetto deve affrontare almeno tre aree tra quelle seguenti. La scelta deve essere coerente con il problema applicativo.

### A. Programmazione concorrente

- Utilizzo di `Thread` e/o `Task`.
- Esecuzione di attività indipendenti.
- Accesso concorrente a risorse condivise.
- Gestione delle race condition.
- Sincronizzazione tramite `lock`, `Interlocked` o strumenti equivalenti.

### B. Programmazione asincrona

- Utilizzo di `async` e `await`.
- Gestione di operazioni che possono richiedere tempo.
- Utilizzo di `Task.WhenAll`.
- Gestione degli errori asincroni.

### C. Produttori e consumatori

- Uno o più produttori di dati o richieste.
- Uno o più consumatori.
- Utilizzo di code o buffer.
- Gestione di buffer limitati.

### D. Sincronizzazione e risorse condivise

- Utilizzo di `SemaphoreSlim`.
- Mutua esclusione.
- Gestione dell'accesso alle risorse limitate.
- Individuazione e prevenzione di deadlock.

### E. Programmazione parallela (facolativa)

- Utilizzo di `Parallel.For` o `Parallel.ForEach`.
- Elaborazione contemporanea di dati indipendenti.
- Confronto tra elaborazione sequenziale e parallela.
- Analisi dei tempi di esecuzione.

---

# 5. Utilizzo dell'intelligenza artificiale

Lo sviluppo del progetto dovrà avvenire **anche (e non solo)** utilizzando una AI in modalità agentica o meno.

Non si tratta semplicemente di chiedere a ChatGPT di scrivere una classe e copiarne il risultato.

L'obiettivo è imparare a utilizzare un agente che possa:

- Esaminare l'intero progetto.
- Leggere e modificare più file.
- Analizzare gli errori.
- Proporre modifiche all'architettura.
- Aggiornare la documentazione.

## 5.1 Strumenti consentiti

È possibile utilizzare uno dei seguenti strumenti.

- Claude Code: Agente AI di Anthropic utilizzabile direttamente dal terminale. Può analizzare il repository, modificare i file, eseguire comandi e lavorare sulle diverse componenti del progetto.
Documentazione: [Claude Code - First day](<https://support.claude.com/en/articles/14552382-your-first-day-in-claude-code>)

- OpenAI Codex: Agente di programmazione OpenAI utilizzabile da terminale o tramite le altre interfacce disponibili. Può esplorare il codice, implementare funzionalità, eseguire test e revisionare le modifiche. Documentazione: [Codex CLI - Getting started](<https://learn.chatgpt.com/docs/codex/cli>)


## 5.3 Configurazione minimale di OpenAI Codex

In alternativa, è possibile utilizzare Codex CLI.

Installazione tramite npm:

powershell

```powershell
npm install -g @openai/codex
```

Verifica:

powershell

```powershell
codex --version
```

Avvio dalla cartella del progetto:

powershell

```powershell
codex
```

Al primo avvio si effettua l'autenticazione con una modalità disponibile per il proprio account.

All'interno della sessione:

text

```text
/init
```

Codex crea un file `AGENTS.md`, utilizzato per fornire all'agente le istruzioni del progetto.

**Anche questo file deve essere versionato su GIT/GITHUB.**

---

# 6. Versionamento del codice e dei prompt

Utilizzare Git per versionare **non soltanto il codice sorgente**, ma anche il **processo di sviluppo assistito dall'intelligenza artificiale.**

L'obiettivo è poter ricostruire:
- Quali istruzioni sono state date all'agente.
- Quali funzionalità sono state richieste.
- Come è stata progettata l'applicazione.
- Quali modifiche sono state effettuate.
- Quali errori sono stati individuati.
- Come sono stati corretti.
- Quali decisioni sono state prese autonomamente dagli studenti.

## 6.1 Struttura obbligatoria del repository

Propongo una struttura simile a questa:

```text
SmartWarehouse/
│
├── src/
│   └── SmartWarehouse/
│       ├── Program.cs
│       ├── Models/
│       ├── Services/
│       ├── Workers/
│       └── Utilities/
│
├── docs/
│   ├── ARCHITECTURE.md
│   ├── REQUIREMENTS.md
│   ├── EXPERIMENTS.md
│   └── AI_USAGE.md
│
├── prompts/
│   ├── 01-project-definition.md
│   ├── 02-architecture.md
│   ├── 03-first-implementation.md
│   ├── 04-concurrency.md
│   └── 05-optimization.md
│
├── CLAUDE.md
│   oppure
├── AGENTS.md
│
├── README.md
├── .gitignore
└── SmartWarehouse.sln
```

La struttura è indicativa e potrà essere adattata al progetto scelto. Non è obbligatorio utilizzare tutti i file dei prompt suggeriti.

## 6.2 Come versionare i prompt

Ogni prompt significativo dovrà essere salvato in un file Markdown nella cartella `prompts`.

Ad esempio:
- prompts/01-project-definition.md


```markdown
# Prompt 01 - Definizione del progetto

Voglio sviluppare un'applicazione Console
in C# con .NET 10.

Il progetto si chiama SmartWarehouse.

L'obiettivo è simulare un centro logistico
nel quale arrivano pacchi da diversi ingressi.

Il sistema deve gestire:
- Generazione dei pacchi.
- Code di ingresso.
- Operatori concorrenti.
- Postazioni con capacità limitata.
- Statistiche finali.

Prima di scrivere codice:
1. Analizza il problema.
2. Individua i requisiti funzionali.
3. Individua i requisiti non funzionali.
4. Proponi un'architettura.
5. Individua le problematiche di concorrenza.
6. Evidenzia i possibili deadlock.

Per ora non scrivere codice.
Voglio prima discutere la soluzione.
```

**Successivamente si potranno avere prompt dedicati alla realizzazione delle singole funzionalità, i quali dovranno far fronte a piccole porzioni di codice, a volte solo singole funzioni relativi ai vari livelli di astrazione (piccole funzioni con principi SOLID, poi classi, moduli, UI, etc..).**

---

## 6.3 Esempio di ciclo di sviluppo

Un possibile flusso di lavoro è il seguente:

1. Definizione del problema
   Lo studente descrive l'idea e chiede all'agente di individuare requisiti e criticità.
2. Progettazione
   L'agente propone classi, responsabilità, architettura e strategie di sincronizzazione. Lo studente discute e approva la soluzione.
3. Prima implementazione
   Si richiede all'agente di creare una prima versione funzionante, senza sviluppare necessariamente tutto il progetto.
4. Verifica
   Si compila il progetto, si eseguono i test e si controllano i risultati.
5. Estensione
   Si aggiungono funzionalità e si affrontano le problematiche di concorrenza e asincronia.
6. Analisi
   Si chiede all'agente di individuare race condition, possibili deadlock, problemi di sincronizzazione e inefficienze.
7. Ottimizzazione
   Si confrontano diverse implementazioni e si misurano i risultati.
8. Documentazione
   Si aggiornano README, documentazione tecnica, prompt e risultati sperimentali.

# 7. Requisiti minimi dell'applicazione

Indipendentemente dal dominio scelto, ogni progetto dovrà prevedere alcune funzionalità comuni.

## 7.1 Interfaccia Console

L'applicazione deve prevedere:

- Un menu iniziale.
- La possibilità di avviare una simulazione o un'elaborazione.
- La possibilità di configurare alcuni parametri, a seconda di quale progetto si è scelto.
- La possibilità di interrompere le operazioni, quando pertinente.
- Una schermata finale con i risultati.

---

# 10. Materiale da consegnare

Al termine del progetto dovrà essere consegnato un repository Git.

## 10.1 README.md

Il README dovrà contenere:
- Nome del progetto.
- Obiettivi dell'applicazione.
- Funzionalità implementate.
- Tecnologie utilizzate.
- Concetti di programmazione concorrente, asincrona e parallela applicati.
- Istruzioni per compilare ed eseguire il programma.
- Esempio di utilizzo.

## 10.2 Documentazione architetturale

Nel file `docs/ARCHITECTURE.md` gli studenti dovranno spiegare:

- Struttura dell'applicazione.
- Responsabilità delle principali classi.
- Relazioni tra i componenti.
- Gestione dei task.
- Strategie di sincronizzazione.
- Gestione degli errori.

# 11. Valutazione

Propongo di mantenere una valutazione su 100 punti, ma di introdurre esplicitamente una componente relativa all'utilizzo consapevole dell'AI.

| Criterio | Punti |
| --- | --- |
| Correttezza funzionale dell'applicazione | 10 |
| Programmazione concorrente, asincrona e parallela | 20 |
| Sincronizzazione e gestione delle risorse | 10 |
| Architettura e qualità del codice | 10 |
| Utilizzo consapevole dell'AI e versionamento dei prompt | 10 |
| Dimostrazione e discussione orale | 40 |
| Totale | 100 |
