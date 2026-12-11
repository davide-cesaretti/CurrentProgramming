# Sviluppo software con AI agentica

# 2. Concetti teorici: dall'LLM all'agente

## 2.1 Che cos'è un LLM

Un Large Language Model (LLM) è un modello addestrato su grandi quantità di dati per riconoscere e generare sequenze, per esempio testo e codice. Riceve un input (prompt e contesto) e produce un output.

Un LLM non è un compilatore e non garantisce che il codice generato sia corretto. Può:
- inventare nomi di funzioni o librerie;
- non considerare casi limite;
- proporre codice che sembra plausibile ma non funziona;
- interpretare male requisiti ambigui.

Per questo il codice va eseguito, testato e revisionato.

## 2.2 Chatbot, assistente di coding e agente

| Modalità | Cosa fa | Esempio |
|---|---|---|
| Chatbot | Risponde in una conversazione | «Spiegami un thread» |
| Assistente di coding | Suggerisce o completa codice | «Scrivi questa funzione» |
| Agente di coding | Esplora il progetto, pianifica, modifica file, esegue strumenti e controlla i risultati | «Implementa la funzione, aggiungi test e correggi gli errori» |

La differenza fondamentale è l'accesso agli strumenti. Un agente può ricevere strumenti per:
- leggere e cercare file;
- modificare file;
- eseguire comandi nel terminale;
- avviare test e compilazioni;
- consultare documentazione;
- interagire con servizi esterni, se autorizzato.

L'agente non è necessariamente autonomo in ogni configurazione: può chiedere conferma prima di modificare file o eseguire comandi.

## 2.3 Il ciclo operativo di un agente

Un agente tipico ripete questo ciclo:

1. **Osserva:** legge il progetto, le istruzioni e i risultati precedenti.
2. **Pianifica:** divide il compito in passi.
3. **Agisce:** legge o modifica file, esegue un comando o usa uno strumento.
4. **Osserva il risultato:** interpreta errori, test, output e differenze.
5. **Corregge o conclude:** ripete il ciclo finché i criteri di accettazione sono soddisfatti.

Schema:

```text
Richiesta
   |
   v
Osservazione del progetto
   |
   v
Piano di lavoro
   |
   v
Azione tramite strumenti
   |
   v
Test / risultato / errore
   |
   +----> correzione e nuovo ciclo
   |
   v
Revisione umana e accettazione
```

## 2.4 Contesto e context window

Il contesto è l'insieme delle informazioni che il modello può usare in un determinato momento: richiesta, istruzioni, file letti, output del terminale e messaggi precedenti.

La *context window* è il limite massimo di informazioni elaborabili in una sessione o in una fase.

Buone pratiche:
- fornire requisiti e vincoli nel repository;
- chiedere all'agente di leggere i file pertinenti;
- mantenere le istruzioni concise e aggiornate;
- non incollare inutilmente nè interi progetti nè documenti infiniti nella chat;
- **chiedere un riepilogo** prima di cambiare fase.

## 2.5 Prompt, specifica e criteri di accettazione

Esempio debole:

> Fai un programma parallelo.

Esempio migliore:

> Nel repository C# esistente, implementa in `src/parallel_counter.cs` una funzione che conta le parole di più file usando `concurrent.futures.ProcessPoolExecutor`. Non modificare l'interfaccia CLI. Aggiungi test per file vuoto, file mancante e più file. Prima descrivi il piano; poi implementa. Esegui i test e riporta il comando eseguito e il risultato.


## 2.6 Tool calling, MCP e integrazioni

**Tool calling** significa che il modello può richiedere l'esecuzione di uno strumento definito dall'applicazione. Per esempio, può chiedere di eseguire `dotnet run --project ...`.

**MCP (Model Context Protocol)** è un protocollo per collegare gli agenti a strumenti e fonti di contesto esterni, per esempio repository, documentazione o servizi aziendali. Un collegamento MCP può ampliare molto ciò che l'agente può fare: va quindi installato e autorizzato solo se necessario.

## 2.7 Regole, skill, subagenti e hook

- **Regole:** istruzioni persistenti, per esempio «usa Python 3.12» o «non modificare i test senza motivarlo».
- **Skill:** procedura riutilizzabile per un'attività, per esempio «come eseguire la suite di test».
- **Subagente:** agente specializzato a cui delegare un sotto-compito, per esempio analizzare i test mentre l'agente principale studia l'implementazione.

# 4. Configurazione iniziale: istruzioni di progetto

Gli strumenti hanno nomi e posizioni diverse per le istruzioni persistenti. `AGENTS.md` è una convenzione riconosciuta da Codex e Antigravity; Claude Code usa principalmente `CLAUDE.md` e può anche leggere `AGENTS.md` in determinati contesti.

Creare nella radice del progetto `AGENTS.md` con questo contenuto:

```markdown
# Istruzioni del progetto

## Obiettivo
Realizzare un programma C# per confrontare esecuzione sequenziale, concorrente e parallela.

## Regole
- Usa .NET 10 o successivo.
- Scrivi codice clean e commenta le parti non ovvie.
- Non introdurre dipendenze senza chiedere.
- Non modificare file fuori dal repository.
- Non fare commit o push senza autorizzazione esplicita.
- Prima di modificare più file, presenta un piano.

## Qualità
- Aggiungi test automatici per ogni funzione importante.
- Gestisci input vuoti e parametri non validi.
- Se una scelta tecnica ha alternative, spiega pro e contro.
- Non inventare risultati di benchmark: esegui il programma e riporta
  ambiente, parametri e misure realmente ottenute.

## Procedura
1. Esamina il repository.
2. Riassumi ciò che hai capito.
3. Proponi un piano.
4. Attendi conferma prima di modifiche ampie.
5. Implementa una parte alla volta.
6. Esegui i test. (se previsti)
7. Mostra il riepilogo dei file modificati e dei test.
```

---

# 5. Laboratorio con OpenAI Codex

Codex è l'agente di programmazione di OpenAI. È disponibile attraverso le superfici supportate dal prodotto, tra cui app, CLI e integrazioni per editor. Le interfacce e le modalità di accesso possono cambiare: seguire la documentazione ufficiale aggiornata.

## 5.1 Avvio

1. Aprire la pagina ufficiale: <https://chatgpt.com/codex>
3. Se si usa l'app Codex, installare l'app ufficiale per il sistema operativo supportato e accedere.
5. Se si usa la CLI, seguire la pagina ufficiale Codex CLI per installazione e autenticazione: <https://learn.chatgpt.com/docs/cli>
6. Aprire la cartella `laboratorio-ai-concorrenza` come progetto.
7. Verificare che l'agente abbia aperto il repository corretto.

Non inserire chiavi API in chat, in `AGENTS.md` o nei file del repository.

## 5.2 Primo controllo: sola analisi

Inviare questo prompt:

```text
Leggi AGENTS.md e analizza il repository.
Per ora non modificare nessun file e non eseguire comandi.
Spiegami:
1. qual è lo scopo del progetto;
2. quali file esistono;
3. quali passi suggerisci per realizzare il laboratorio;
4. quali dubbi o rischi hai individuato.
```

Controllare che la risposta sia coerente con i file reali.

## 5.3 Chiedere un piano

```text
Prepara un piano in piccoli passi per creare un programma Python
che confronti una versione sequenziale, una con thread e una
con processi per un carico CPU-bound.

Non modificare ancora i file.
Indica file da creare, test necessari, possibili problemi di
correttezza e come misurerai il tempo.
```

Leggere il piano. Correggere eventuali assunzioni sbagliate prima di autorizzare l'implementazione.

## 5.4 Autorizzare un primo compito limitato

```text
Implementa soltanto la funzione pura che conta le occorrenze
di un carattere in una stringa in src/.
Aggiungi test automatici in tests/ per:
- stringa vuota;
- carattere presente più volte;
- carattere assente;
- stringa Unicode.

Non modificare altri file.
Mostra il diff e lancia i test. Se un comando richiede autorizzazione,
chiedimela.
```

Controllare il diff e i risultati dei test. Non approvare automaticamente comandi che non si comprendono.

## 5.5 Revisione con Codex

Chiedere:

```text
Rivedi le modifiche non ancora accettate come farebbe un reviewer.
Cerca bug, casi limite, test mancanti e complessità non necessaria.
Non modificare i file. Riporta prima i problemi più importanti
e indica file e righe interessate.
```

---

# 6. Laboratorio con Claude Code

Claude Code è l'agente di coding di Anthropic. Può lavorare da terminale, editor e altre superfici supportate.

## 6.1 Installazione e accesso

1. Aprire <https://code.claude.com/docs/en/overview>.
2. Scegliere la modalità disponibile e consentita dalla scuola.
3. Per la CLI, seguire la sezione ufficiale Quickstart della documentazione.
4. Accedere con il metodo previsto dal proprio account o dall'organizzazione.
5. Aprire un terminale nella cartella del repository.

La documentazione ufficiale descrive anche l'uso di Claude Code nell'app Claude Desktop e nelle estensioni per editor. Le opzioni possono dipendere dal piano e dal sistema operativo.

## 6.2 Primo avvio

Se è installata la CLI:

```bash
claude
```

Verificare che la sessione sia partita nella cartella corretta. Se viene chiesto di autorizzare il repository, controllare che il percorso sia quello del laboratorio.

## 6.3 Inizializzare le istruzioni

Claude Code usa normalmente `CLAUDE.md`. Per generare una prima bozza, si può usare:

```text
/init
```

L'agente può creare o aggiornare `CLAUDE.md` dopo aver analizzato il progetto. Leggere il risultato e verificare che non contenga istruzioni inventate.

Per il laboratorio, mantenere anche `AGENTS.md` come riferimento condiviso tra strumenti. Se necessario, chiedere a Claude di creare un `CLAUDE.md` breve che rimandi alle regole comuni, senza duplicarle in modo divergente.

Esempio di `CLAUDE.md`:

```markdown
# Contesto Claude Code

Leggi prima AGENTS.md nella radice del repository.
Le regole comuni, i limiti e i criteri di test sono definiti lì.
Non contraddire AGENTS.md.
Prima di modifiche ampie, proponi un piano e attendi conferma.
```

## 6.4 Usare la modalità di pianificazione

Chiedere:

```text
Analizza il progetto e proponi un piano per implementare
un confronto didattico tra esecuzione sequenziale, thread e processi.
Non modificare file durante questa fase.
Indica come testerai la correttezza e come eviterai benchmark ingannevoli.
```

Se la versione e l'interfaccia lo prevedono, usare la modalità Plan o il comando equivalente per mantenere l'analisi in sola lettura.

## 6.5 Implementazione controllata

```text
Implementa il primo componente del piano: la versione sequenziale
del conteggio CPU-bound. Aggiungi test con pytest.
Non implementare ancora thread o processi.
Non modificare la struttura del progetto.
Esegui i test e mostra il diff.
```

Esaminare i cambiamenti prima di passare al compito successivo.

## 6.6 Permessi e impostazioni

Claude Code dispone di impostazioni a diversi livelli, tra cui:
- impostazioni personali;
- impostazioni condivise nel progetto (`.claude/settings.json`);
- impostazioni locali non condivise;
- impostazioni gestite dall'organizzazione.

Per una classe, non serve configurare permessi permissivi. Lasciare attive le richieste di conferma e approvare solo operazioni comprese. Non usare modalità che concedono automaticamente accesso illimitato al terminale o ai file.

Comandi utili, se disponibili nella versione utilizzata:
- `/help`: aiuto;
- `/permissions`: visualizza e gestisce i permessi;
- `/doctor`: diagnostica dell'installazione;
- `/init`: genera istruzioni iniziali.

La disponibilità e il comportamento dei comandi possono cambiare: verificare la documentazione della versione installata.

---

# 7. Laboratorio con Google Antigravity

Antigravity è l'ambiente agentico di Google, con superfici che possono includere IDE, app, CLI ed estensioni. Offre un flusso in cui l'agente esplora il progetto, prepara un piano, usa strumenti e restituisce modifiche da verificare.

## 7.1 Installazione

1. Aprire <https://antigravity.google/docs/getting-started>.
2. Scegliere la superficie supportata dal computer e autorizzata dalla scuola.
3. Scaricare l'installer ufficiale oppure installare l'estensione ufficiale per l'editor compatibile.
4. Installare e avviare il prodotto.
5. Accedere con l'account consentito.
6. Aprire la cartella `laboratorio-ai-concorrenza` come workspace o project.

Per le estensioni, seguire la guida specifica del proprio editor: requisiti e disponibilità possono variare.

## 7.2 Creare il progetto e verificare i confini

1. Creare un nuovo Project o Workspace.
2. Aggiungere esclusivamente la cartella del laboratorio.
3. Verificare il percorso mostrato.
4. Se è disponibile una modalità con Git worktree isolato, è una buona scelta per esperimenti paralleli.
5. Non aggiungere cartelle personali, home directory o repository estranei.

## 7.3 Regole di workspace

Antigravity riconosce istruzioni di progetto come `AGENTS.md` e `GEMINI.md`, oltre a regole modulari nella cartella `.agents/`, a seconda della superficie.

Usare il file `AGENTS.md` preparato nella sezione 4. Controllare nelle impostazioni di Customizations/Rules che le regole del workspace siano state rilevate.

## 7.4 Primo prompt in modalità prudente

```text
Leggi AGENTS.md e ispeziona il workspace.
Non modificare file e non eseguire comandi.
Riassumi struttura, obiettivo, test disponibili e piano proposto.
Indica quali strumenti vorresti usare e perché.
```

## 7.5 Piano e implementazione

```text
Prepara un piano per aggiungere una versione sequenziale,
una versione concorrente con thread e una parallela con processi
per un carico CPU-bound.
Prima mostra il piano e i test previsti.
Non modificare file finché non approvo.
```

Dopo aver controllato il piano:

```text
Implementa solo la versione sequenziale e i relativi test.
Esegui i test, mostra il diff e spiega le scelte.
Non passare alle altre versioni.
```

## 7.6 Controllare modalità e permessi

Antigravity può offrire modalità operative differenti, ad esempio pianificazione, esecuzione predefinita e modifica dei file con diversi livelli di conferma. I nomi e i controlli dipendono dalla versione.

Per il laboratorio:
- iniziare con una modalità di pianificazione o prudente;
- non autorizzare accessi a cartelle esterne;
- controllare i comandi del terminale;
- usare la revisione dei diff o degli artefatti;
- chiedere test e prove concrete prima di accettare.

Le regole di sicurezza e i guardrail sono descritti nella guida ufficiale Antigravity su verification and guardrails.

---

# 9. Lavorare in modo agentico: delega e parallelismo degli agenti

Esempio di suddivisione del lavoro:

| Ruolo | Compito | Output atteso |
|---|---|---|
| Agente A | Analizzare requisiti e architettura | Piano e rischi |
| Agente B | Preparare test | Test e casi limite |
| Agente C | Fare code review | Elenco problemi |
| Agente principale | Integrare e verificare | Codice funzionante |


---

# 10. Fonti ufficiali e approfondimenti

Le interfacce e i prodotti AI cambiano frequentemente. Prima della lezione, il docente dovrebbe verificare installazione, disponibilità per account scolastici, requisiti e modalità di accesso.

## OpenAI Codex
- Codex CLI: <https://learn.chatgpt.com/docs/cli>
- Risorse per sviluppatori Codex: <https://developers.openai.com/learn/codex>
- Guida ai workflow iterativi con Codex: <https://developers.openai.com/cookbook/examples/codex/iterating-development-workflows-with-codex>

## Anthropic Claude Code
- Panoramica e avvio: <https://code.claude.com/docs/en/overview>
- Come funziona Claude Code: <https://code.claude.com/docs/en/how-claude-code-works>
- Impostazioni e livelli di configurazione: <https://code.claude.com/docs/en/settings>

## Google Antigravity
- Guida introduttiva: <https://antigravity.google/docs/getting-started>
- Come funzionano gli agenti: <https://antigravity.google/docs/learn/how-agents-work/>
- Regole e workflow: <https://antigravity.google/docs/rules-workflows/>
- Verifica e guardrail: <https://antigravity.google/docs/learn/verification-and-guardrails/>
