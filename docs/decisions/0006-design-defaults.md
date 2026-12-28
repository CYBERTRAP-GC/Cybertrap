# 0006. Working values for the gaps of the GDD

- **Date**: 2026-12-24
- **Status**: proposed
- **Deciders**: dev lead
- **Board task**: T305

## Context

The simulation and economy tasks (T034, T039 and later) need values that the GDD does not give, or gives only as an example ("for example −40 %"): game length, score, infection model, stock price, budget, accounts, text commands, export.

The Cyber team has not answered yet (first review on 8 January 2027). These are **working values for the alpha**, chosen so that development is not blocked. They are not decisions of the GDD, and the Cyber team has not validated them.

The numbers live in `Assets/_Project/Data/Balance/` (record 0005). This record holds the rules that read them and the reasons. A "game minute" is a minute of crisis time; `clock.json` plays ten of them in one real minute.

| File | Content |
| ---- | ------- |
| `propagation.json` | spread of the attack, EDR, detection alert |
| `propagation.discovery.json`, `propagation.expert.json` | overlays for the two other difficulty levels |
| `economy.json` | stock price, budget, power-ups |
| `session.json` | game length, loss of the headquarters, ending threshold, compressed deadlines |
| `score.json` | score weights and caps |
| `actions.json` | duration of the player actions |
| `accounts.json` | ordinary accounts and password reuse |

## Options considered

### Which hosts the attack can reach

1. **Allowed flows only.** Low cost. The flows of the information system never cross sites, and user VLANs only receive flows from the IT support VLAN, so from most starting points the headquarters cannot be encrypted and one of the three defeats of the GDD is out of reach.
2. **Allowed flows, including flows between sites, and deployment by a domain controller.** Medium cost: the IT model needs a schema version 2. It gives the player a clear dilemma (protect or cut off the directory).
3. **Flat network inside each site.** Low cost, but VLANs and flows stop mattering, which is what the game teaches.

### How the spread is drawn

1. **Each healthy host that can be reached draws once per period.** Low cost, one `SimRandom` draw per candidate, easy to reason about.
2. **Each infected host picks targets.** Same curve on average, more code and more draws.
3. **One new target every N minutes, without probability.** Predictable but mechanical.

### Stock price

1. **One-off events and a constant fall.** Low cost, but the price never stabilises (the GDD says it does when the spread is stopped) and cutting off everything costs no more than playing well.
2. **The fall depends on the state of the information system, plus events.** Medium cost.
3. **The price converges towards 100 minus penalties.** Medium cost; once the attack is contained, time no longer costs anything.

### Defeat threshold

A −60 % threshold is harder to reach than −40 %, so it makes the game easier, not harder. What sets the difficulty is the threshold compared with the size of the price falls.

1. **−40 % (the GDD example) with falls scaled up by half.** Matches the GDD and US35.
2. **−60 % with falls doubled.** Close in difficulty, more dramatic, needs the GDD and US35 updated.

## Decision

Option 2 for reach, option 1 for the draw, option 2 for the price, option 1 for the threshold.

### Game length and clock

- 90 minutes of play for every difficulty level, debriefing not included (GDD and US69: 90 to 120 minutes).
- Assumption for the scenario: acts 1 and 2 take about 30 real minutes, the crisis about 60.
- In team mode, only the trainer changes the speed, as for pause (record 0003).

### Spread (T034)

- Every `tickPeriodGameSeconds`, each healthy host that can be reached draws once with `SimRandom`: `p = 1 − exp(−force × period)`, where `force` is in "per game minute" and the period in game minutes.
- `force` is the sum of each rate multiplied by the share of the source VLAN that is infected or encrypted and not isolated:
  - same VLAN;
  - each VLAN with an allowed flow to this one, counted once however many flows link them;
  - the same for flows between sites, which use an inter-site link and stop when it is cut.
- **Domain deployment**: once a domain controller has been infected for the deployment delay and is not isolated, its rate is added for every host of its site, and of the sites it can reach through a working inter-site link.
- A host protected by an EDR has its `force` multiplied by `edrRateFactor`. The EDR raises an alert after an infection with the chance and delay of the file.
- An isolated host neither spreads nor gets infected.
- An infected host becomes encrypted after a delay drawn between the two bounds. An encrypted host keeps spreading until it is isolated.
- Isolating a host also stops its pending encryption, because the host automaton (T020) has no transition from isolated to encrypted. This is generous compared with reality.
- The alerts the engine raises on its own (US25): an encryption at once, an infection only when an EDR detects it. One VLAN gets at most `detectionAlertsPerVlan` alerts of each kind, so that a spreading attack does not drown the SOC feed.

### Stock price (T039)

- The price starts at `startPrice` and never goes under zero. After the crisis is declared, a rise cannot take it above `recoveryCeilingPrice`; the ceiling never pushes a price down.
- Continuous part:
  - loss per game minute = `fullOutagePriceLossPerGameMinute` × unavailable share;
  - loss = `fullEncryptionPriceLoss` × newly encrypted share;
  - gain = `fullRestorationPriceGain` × restored share.
- A "share" is weighted by site activity: the sum over sites of the site weight × the part of its hosts concerned, divided by the sum of the weights. Unavailable means encrypted or isolated. The weights belong to the IT model (schema version 2), not to the balance.
- A host that was encrypted stays encrypted while it is isolated: cutting it off restores nothing.
- The origin is the site of the first compromised host. The spread is stopped when no compromised host is connected any more.
- What the model cannot see for itself (crisis declared, ransom note, leak, statements, notifications, boss steps) reaches it as a `MarketNewsPublished` event from the module that makes it happen. None publishes one yet.
- Events apply once per occurrence:
  - the first encrypted host of a site other than the origin: `newSiteHit`, or `londonHit` instead for London;
  - `ransomNote` and `spreadStopped`: once per game;
  - `clumsyStatement`, `lateNotification`, `goodCommunication`: once per statement or notification;
  - `bossStepPassed`: once per boss step;
  - `dataLeak`: a partial leak announced by the scenario (the massive leak is a defeat).

### Defeats and endings

- Defeats: the price falls under `defeatBelowPrice`; the headquarters (Paris) reaches `headquartersLostEncryptedPercent` of encrypted hosts; a massive leak is published, which happens when the ransom ultimatum expires while the exfiltration path is still open. The ultimatum length is scenario data.
- Endings: **controlled** = no defeat and final price of at least `masteredEndingMinPrice`; **out of control** = any defeat; **costly** = everything else, including time running out.

### Deadlines

A deadline is kept at clock scale up to `deadlineUnscaledUpToGameSeconds` (4 h); the part beyond is divided by `deadlineCompressionFactor`, and the player is told it is compressed. In real minutes at speed ×1: 4 h gives 24, 24 h gives 30, 72 h gives 44. Compressing only the long deadlines by a fixed factor would have made a 24 h deadline shorter than a 4 h one. The real durations come from the expert.

### Score (T147)

- Weights in `score.json`: final price, preserved hosts, deadlines met, communication quality.
- Price component: zero at the defeat threshold, full marks at the recovery ceiling (both read from `economy.json`).
- Other components: share of hosts preserved, share of deadlines met, share of successful messages.
- A paid ransom caps the score. A restoration started before eradication multiplies the hosts component by `earlyRestorationHostsFactor`.

### Budget and power-ups

The five power-ups of the GDD, with their costs in `economy.json`. Insurance and offline backups are **activated** during the crisis, not bought: nobody subscribes to an insurance after the attack. The financial effect of the insurance is not defined yet.

### Accounts (T306, T074)

- One standard account per workstation, generated from the host groups. A keylogger captures the account of the person logged in.
- On IT or administration workstations, `privilegedAccountOnItHostsPercent` of the captured accounts are privileged.
- `sharedLocalAdminPasswordPercent` of the workstations of a site share the same local administrator password.
- An account with strong authentication cannot be used on its own to come back.
- No password, even a fake one, appears in the content.

### Text commands (T153)

Game verbs that imitate no real tool: `aide`, `etat`, `isoler`, `rétablir`, `bloquer`, `couper`, `desactiver`, `reinitialiser`, `capturer`, `restaurer`, `nettoyer`, `couper-agent`. In team mode each role only gets its own actions. The words shown to the player come from localization keys.

### Export (T154)

CSV (UTF-8, `;` separator) and JSON, one line per team: session, team, seed, difficulty, score and its components, the seven learning objectives, ending reached. A second file holds the decision log. This can still change (record 0003).

## Expected behaviour

Orders of magnitude from a Python approximation run on the information system proposed for Orsea (3,113 hosts, medians over seeds, starting in the Paris finance VLAN, actions instantaneous). They are a target for T034 and T039 and the thing to show the Cyber team, **not** a test of the real code.

Without any reaction, in game minutes:

| | Discovery | Standard | Expert |
| - | - | - | - |
| Domain controller infected | 57 | 31 | 20 |
| Headquarters lost | 163 | 99 | 70 |

Standard, isolating the starting VLAN and the domain controller, lowest price reached (defeat under 60):

| Reaction after | Encrypted hosts | Good communication | Average | Bad |
| - | - | - | - | - |
| 20 min | 1 | 90 | 79 | 70 |
| 40 min | about 50 | 79 | 68 | 56 |
| 60 min | about 400 | 75 | 62 | 51 |
| 80 min | about 3,100 | 22 | 6 | 0 |
| everything cut off at once | 0 | 59 | 41 | 25 |
| no reaction | about 3,100 | 0 | 0 | 0 |

The price figures also assume a simple restoration (between 250 and 550 game minutes) and fixed lists of communication events.

## Consequences

- **T306 moves before T033 and T034.** Schema version 2 of the IT model needs: EDR per host group and per server; site activity weight, time zone and headquarters flag; flows between sites through an inter-site link, in each direction; flow protocols (to block a port); backups; generated ordinary accounts. Version 1 stays readable. Record 0007.
- T034 and T039 each bring a settings type, a loader and a test over the real files (record 0005). No code reads these files yet. The files are flat, so the current reader needs no change.
- The two difficulty overlays follow record 0005. US57 may move them.
- **To be validated by the Cyber team**: spread speeds and encryption delay, EDR effect and alert, isolation stopping encryption, domain deployment, price reactions, action durations, account assumptions.
- **To be validated by the expert**: notification deadlines. The European regulation usually quoted for the financial sector ([Delegated Regulation (EU) 2025/301](https://eur-lex.europa.eu/eli/reg_del/2025/301/oj)) was not checked for this record.
- **Open**: duration of releasing a host from isolation (T045); financial effect of the insurance; whether Expert also shortens deadlines (GDD: "strict regulatory deadlines", US57).
- Revisit all values at the first playtest.

## Sources

They support the direction of a choice, not its number.

- Encryption speed varies widely, from minutes to hours: [Splunk SURGe](https://www.splunk.com/en_us/blog/security/ransomware-encrypts-nearly-100-000-files-in-under-45-minutes).
- Domain controllers are breached in most human-operated attacks: [Microsoft](https://www.microsoft.com/en-us/security/blog/2025/04/09/how-cyberattackers-exploit-domain-controllers-using-ransomware).
- Group Policy is used to deploy ransomware: [MITRE ATT&CK T1484.001](https://attack.mitre.org/techniques/T1484/001/).
- A severe market reaction: Equifax lost 14 % then 8 % over the two sessions after its disclosure ([TechCrunch](https://techcrunch.com/2017/09/11/equifax-shares-tumble-another-8-after-credit-score-hack/amp/)). The −40 % of the game is a deliberate exaggeration.
