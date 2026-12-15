# 0003. Hosts, network scope, role views and pause

- **Date**: 2026-12-15
- **Status**: accepted
- **Deciders**: dev lead, from the product owners' answers to the open questions of the architecture page and the mock-ups
- **Board task**: T019, T041, T118, T132 (stories US07, US52, US53)

## Context

Decision D9 and several network and team-mode questions were open after the review of 14 December. They were put to the product owners. This record keeps the answers that change how the code is built.

## Decision

| Topic | Answer | Effect on the code |
| ----- | ------ | ------------------ |
| Hosts | About 3,000 hosts are simulated in the backend. No screen draws 3,000 objects. | The simulation model holds all hosts. Screens show a reduced picture (D9, below). |
| Network | Local network only. No Internet play, no relay server. | The transport only has to work on a LAN. T041 and T118 do not deal with NAT or a relay. |
| Role views | In team mode a player sees only the screen of their role. The navigation keys 1 to 4 and the screen tabs are turned off. | `GameStateView` is filtered per role (T132). The Crisis cell screen is shared by two roles (crisis lead and communication). |
| Pause | In team mode only the trainer can pause, for a technical emergency. It is not a game feature. | No pause button for players in team mode. The pause command checks the trainer role. Solo play is not covered by this answer. |
| Trainer | The trainer follows one team session. Several teams in parallel were not asked for. | No central server across sessions. The trainer dashboard (T180) reads one session. |
| Score and export | Weighting of the four score criteria and the export format can wait. | Nothing to decide before the export format (T147, sprint 11) and the score calculation (T154, sprint 12). |

## D9: hosts simulated and desks shown

The option "one desk is one host" is dropped, because it cannot hold 3,000 hosts. What remains open is the choice between a desk that stands for a group of hosts (dominant state plus a proportion bar) and showing chosen hosts only. It is settled before T019, because the data schema must say which desk or group a host belongs to.

## Consequences

- The architecture page is updated: D4 reads "LAN only", D9 shows the answer and what remains open.
- In team mode the pause drawn in the mock-ups becomes trainer-only.
- A change of one of these answers means a new record that supersedes the line concerned.
