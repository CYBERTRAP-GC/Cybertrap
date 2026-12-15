# 0004. IT model schema: D9 settled, topology at VLAN level, model in Core

- **Date**: 2026-12-15
- **Status**: accepted
- **Deciders**: dev lead
- **Board task**: T019 (story US07)

## Context

Record 0003 left D9 open and said it had to be settled before T019, because the data schema must say which desk or group a host belongs to. While framing T019, three more questions came up: what the IT model file describes between hosts, where the model types live, and how the JSON is read. T020 (host automaton), T022 (Network screen prototype) and T021 (Floors prototype) all read this schema in the same sprint.

## Options considered

**D9, hosts and desks** (see the architecture page)

1. One desk is a group of hosts: dominant state plus a proportion bar, and a list to reach one host. About 2 to 3 days.
2. Show chosen hosts only. About 3 to 4 days, and the picture shifts when the sample does.

**Links between hosts**

1. **Topology at VLAN level.** The file describes sites, VLANs, network devices, VPN links, inter-VLAN routes and which VLAN each host belongs to. Host neighbours are not stored: propagation derives them. Small, readable file; "isolate a VLAN" and "cut a VPN link" (US23) are objects of the file.
2. **Host graph.** Every host has explicit neighbours. Finest propagation, but a 300-host VLAN is about 90,000 edges, which cannot be written by hand, so the file needs a VLAN-level description anyway.

**JSON reading**

1. `JsonUtility` (built in): no dictionaries, no polymorphism, and unusable by the `dotnet/` test project of D1.
2. `com.unity.nuget.newtonsoft-json`: works the same in Unity and in plain .NET.

## Decision

| Topic | Choice |
| ----- | ------ |
| D9 | A desk stands for a group of hosts (first option). The schema gives every host a desk. |
| Links | Topology at VLAN level (first option), plus an optional `reach` on a host for explicit exceptions (for example a server only reachable from some VLANs). Whether the runtime materialises host-to-host edges stays open until T020 and T034. |
| Hosts in the file | Servers and special hosts are listed one by one. User workstations are declared as groups (site, VLAN, desk, count, name pattern), expanded at load time with no randomness, so the same file always gives the same hosts. |
| Ids | Strings in the file. The loader assigns integer indexes in declaration order. |
| Where the code lives | The immutable model types are in `Cybertrap.Core`, because `Simulation` depends on `Core` only and must read the model without referencing `Content`. The JSON objects, the loader and the validator are in `Cybertrap.Content`. |
| JSON library | `com.unity.nuget.newtonsoft-json` 3.2.2, used by `Content` only. |
| Technical names | Host names, VLAN names and subnets are content data, not localised. Site names go through a localization key. |
| Not in the file | Compromise state, keyloggers, backup state (run time and scenario variables, US56), time zone and activity weight of a site (scenario and economy content). The schema has a version number, so these can be added later. |

## Consequences

- US08 says propagation goes "by links, VLAN and VPN". The GDD does not say whether "links" means host links or network links. This record reads it as network links. To confirm in T034.
- The `HostTable` sketch of the architecture page (neighbour arrays `LinkStart` and `LinkTo`) is a candidate for the runtime, not a promise. T020 decides.
- The Cyber Security group reviews the topology (VLAN names, segmentation, place of the directory) before the full Orséa file of T033. The sample file in the tests is test data, not scenario content.
- Package licence: the Unity package is under the Unity Companion License, and it wraps Newtonsoft.Json 13.0.2, which is MIT. The repository only holds the reference in `Packages/manifest.json`, not the library, so nothing is redistributed. The team is told when the package PR is opened (CONVENTIONS section 9).
- The architecture page is updated: D9 shows this answer.
