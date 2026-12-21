# 0008. Network library for team mode

- **Date**: 2026-12-21
- **Status**: proposed. To be confirmed after the feasibility test of T026, then checked again at T053.
- **Deciders**: dev lead
- **Board task**: T026, T041, T053 (story US51)

## Context

D4 of record 0002 chose "the multiplayer package or its transport used as a pipe, with our own messages for commands, events and snapshots", to be confirmed by a short test in T026. It does not say which library. Record 0003 added: local network only, no relay, and pause for the trainer only in team mode.

Team mode (2 to 5 players, one role per screen) is "souhaitable" in the GDD annex and the GDD names it as the biggest schedule risk. The GDD fallback is several players on one PC, one screen each.

New input from the dev lead on 2026-12-21. The GDD does not state it, so the team has to confirm it:

- The trainer's PC is the host. Players are clients.
- There is one team per session, as already written in record 0003. The words "suivi des équipes" in the GDD (session dashboard) mean the team in progress.

What this changes:

- Only one address to give out, and only the trainer PC needs an inbound firewall rule.
- A player who disconnects does not stop the game.
- The dashboard, the pause, the recorder and the export read the simulation locally on the trainer PC.
- The trainer PC becomes a single point of failure. A server-side autosave (T152) limits the loss.

The simulation has no GameObject per host, and a joining or reconnecting client receives a full snapshot in the save-file format (T031). Needs used to compare the options:

1. Carry three message kinds: commands, event batches, snapshots.
2. A full snapshot at the 3,000-host target passes through the transport (size and time to measure).
3. Mid-game join and reconnection (T171).
4. Reliable, ordered delivery. Transmission is a sensitive point for the team.
5. Small cost in S3, where role F is already at 5 of 5 days.
6. Maintained code preferred to home-made code.

## Options considered

1. **A. Netcode for GameObjects used as a pipe.** Its custom messages are not bound to any GameObject. No replicated objects, scene management switched off, its connection approval and reconnection helpers not used.
   - Advantages: code maintained by Unity. The trainer as host is the library's default model (`StartHost` with a local client of the trainer role), and a direct LAN connection is its default mode. Large messages can be sent fragmented, with a size limit that can be set. WebGL clients would be possible. Shortest path to a go or no-go, about 2 days on T041.
   - Costs and risks: a library made for object replication, so friction is possible. A `NetworkManager` in the boot scene. Handshake and reconnection are written by us. Testable only in Unity (PlayMode), not in the `dotnet/` CI (T303).
2. **C. LiteNetLib.** Third-party reliable UDP library.
   - Advantages: small, MIT licence, ordered and unordered reliable modes, automatic fragmentation of reliable packets. Does not depend on Unity, so the protocol can be tested in the `dotnet/` project (D1, T303). No scene management to worry about.
   - Costs and risks: a new dependency, to add to the asset and licence registry and to the credits (US89, T177), with the repository public (record 0002). Integrated by sources or OpenUPM, not as a precompiled DLL. Server, local client and the whole connection are ours. No browser support (no UDP sockets), so no team mode in WebGL. About 2 to 3 days on T041.
3. **Unity Transport alone.** Between A and C in cost. Reliable plus fragmentation tops out around 88 KB per message by default, so a large snapshot must be cut by hand. No clear gain over A. Not retained.
4. **NGO with replicated objects** (D4 option 1). No GameObject per host. Rejected in record 0002.
5. **Home-made TCP.** Risky, and a proven library is better. Rejected.
6. **Lockstep** (every client simulates). Floats can diverge between machines and each client needs the full state. Not retained.

Both A and C need the same work from us: the transport interface, the three message types with a handshake (protocol version, requested role), the snapshot on join, reconnection, filtering by role, and a lobby on the trainer PC. The difference is about 1 day. All durations are estimates, to be replaced by measures from T041.

## Decision

Proposed, to be confirmed by the dev lead:

| Topic | Choice | Why |
| ----- | ------ | --- |
| Interface | A transport interface between the session and the library, as a pure pipe: send a command, an event batch, a snapshot. | Mandatory whatever the library. Switching from A to C then costs about 1 day (an adapter). |
| Prototype T041 | Option A, trainer PC as host, without NGO's approval or reconnection. | Role F has no free time in S3. A is the shortest path to a go or no-go, and transmission rests on code maintained by Unity. |
| Switch to C | If the protocol must be tested in CI without Unity, if NGO shows friction on day 1 (scenes, `NetworkManager`, snapshot too big for the fragmented limit), or if the criteria below fail with A. | C is the other candidate and the switch is cheap if the interface stays a pipe. |
| WebGL team mode | Not required. | Only A allows it, if it ever becomes a need. |

Test for T041: one trainer PC and two client PCs on a real local network.

| # | Criterion | Result |
| -- | --------- | ------ |
| 1 | Full snapshot at 3,000 hosts: size and transfer time, within a limit to set after the first measure | to fill |
| 2 | A client joins mid-game and shows the same state as the host | to fill |
| 3 | Ten minutes of play without desynchronisation | to fill |
| 4 | A client disconnects and reconnects, the game continues | to fill |
| 5 | Days really spent, against the 2 planned | to fill |

If the criteria fail with the first library, try the other one. T053 then decides: go, or fall back to one PC.

## Consequences

- T026 is met by this record and the test results, once filled in. D4 of record 0002 stays valid, and this record only names the library. If A fails and C is taken, this record is superseded by a new one.
- The wording of T026, T041 and T053 on the board can say "trainer server plus two clients". US58, T180, US50 and US59 use "suivi des équipes" and "classement": read them as the team in progress. The ranking of US59 needs a small results file kept on the trainer PC.
- The handshake needs a light check, such as a session code shown by the trainer, so that a client from another room does not join by mistake. No sensitive data is exchanged, the level is still to define.
- The first run on the trainer PC raises the Windows firewall prompt.
- To check in the real classroom before T053: Wi-Fi client isolation, a locked firewall or missing admin rights on the trainer PC can block the connection with either option.
- Not covered by the GDD, to settle with the team: a session without a trainer, whether the trainer plays a role (assumed no), and what "one screen per player on the same PC" means in practice for the fallback (T159).
- Facts about the libraries come from their public documentation as read on 2026-12-21. Check the versions installed in the project before relying on them.
