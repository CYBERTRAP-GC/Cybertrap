# 0007. IT model schema version 2

- **Date**: 2026-12-28
- **Status**: proposed
- **Deciders**: dev lead
- **Board task**: T306 (story US07)

## Context

Record 0006 lets the attack cross sites and be deployed by a domain controller, gives an EDR an effect, weighs each site in the share price and generates the accounts of ordinary users. Version 1 of the IT model file (record 0004) carries none of this. Record 0004 had left the time zone and the activity weight of a site for later.

## Options considered

### Flows between sites

1. **A section of their own, `interSiteFlows`, that names a VPN link.** Low cost. Cutting the link stops the flows, and version 1 routes do not change.
2. **Let `via` of a route name a device or a link.** One list, but one field with two meanings and two sets of ids.

### Accounts of ordinary users

1. **Generate one per workstation from the host groups.** Low cost, nothing to type, and the same file gives the same accounts.
2. **List them in the file.** About 3,000 lines that say nothing.

## Decision

Option 1 for both. Version 2 adds:

| Where | Added | Used by |
| ----- | ----- | ------- |
| `sites` | `activityWeight`, `utcOffsetHours`, `headquarters`, `marketCritical` | price (T039), end conditions (T145), Istanbul (T122) |
| `hostGroups`, `hosts` | `edr` | spread (T034) |
| `hostGroups` | `itStaff`, `strongAuthentication` | accounts (T074, T087) |
| `routes` | `protocols` | blocking a port (T045, T050) |
| `interSiteFlows` | `fromVlan`, `toVlan`, `link`, `protocols` | spread across sites (T034) |
| `accounts` | `strongAuthentication` | return of the attacker (T087) |
| `backups` | `id`, `kind`, `host`, `covers` | restoration (T127) |

- `marketCritical` is not in the list of record 0006. It says which site makes the price fall faster (London in the scenario) without writing a site id in the code or in the balance.
- The state of the backups (sound, uncertain, encrypted) stays out of the file, as in record 0004: it is game state or a scenario variable (US56, T136).
- A version 1 file still loads: every site weighs the same, there is no headquarters and no account is generated. A version 2 field in a version 1 file is an error.

## Consequences

- The fields are described in [`docs/data/it-model-schema.md`](../data/it-model-schema.md).
- The model now holds about one account per workstation.
- A flow joins two sites that share a link. A flow between two subsidiaries that go through the headquarters cannot be written: add it when the scenario needs it.
- The workbook export of the Cyber exchange has to write version 2 before the Orsea file (T033).
- **To be validated by the Cyber team**: which hosts have an EDR, which flows cross sites, the protocols of each flow, the backups.
