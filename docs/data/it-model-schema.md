# IT model file

The IT model describes the company IT system: sites, VLANs, network devices, hosts, accounts and backups. It is a JSON file read at start-up by `ItModelLoader` (`Cybertrap.Content`), which gives an immutable `ItModel` (`Cybertrap.Core.Model`). Decisions behind the shape: records [0004](../decisions/0004-it-model-schema.md) and [0007](../decisions/0007-it-model-schema-v2.md).

The file never holds game state. Whether a host is infected, which accounts a keylogger stole, whether a backup is still sound or what a site produces are decided while playing, from the scenario and the balance data.

## Versions

`schemaVersion` is `2`. A file at version `1` still loads: every site weighs the same, there is no headquarters and no account is generated. A version 2 field in a version 1 file is an error.

## Reading rules

- Field names are written in camelCase. An unknown field is an error, because it is almost always a typo.
- Enum values are written as text (`"vpnGateway"`), never as numbers. A missing enum value is reported, not defaulted.
- Ids are strings, unique in their list. The loader gives each entity an integer index in the order of the file. Hosts and VLANs are compared by id, never by position in a list.
- Host names, VLAN names, subnets and protocol names are content, not player text: they are not localized. Only the display name of a site goes through a localization key (`nameKey`).

## Sections

Fields marked **v2** need `schemaVersion` 2.

| Section | Fields |
| ------- | ------ |
| `sites` | `id`, `nameKey`; **v2**: `activityWeight`, `utcOffsetHours`, `headquarters` (optional), `marketCritical` (optional) |
| `desks` | `id`, `site`, `zone`. A desk stands for a group of hosts on a floor (decision D9). |
| `vlans` | `id`, `site`, `tag` (1 to 4094, unique in the site), `subnet` (IPv4, for example `10.1.20.0/24`), `kind` (`users`, `servers`, `dmz`, `management`) |
| `devices` | `id`, `site`, `kind` (`router`, `firewall`, `vpnGateway`), `vlans` (the VLANs attached, all in the device site) |
| `links` | `id`, `kind` (`lan` or `vpn`), `from`, `to` (device ids). A `lan` link stays inside one site. A `vpn` link joins two `vpnGateway` devices of two different sites. |
| `routes` | `fromVlan`, `toVlan`, `via`: traffic allowed from one VLAN to another through a device attached to both. **v2**: `protocols` (optional) |
| `interSiteFlows` | **v2**: `fromVlan`, `toVlan`, `link`, `protocols` (optional): traffic allowed from a VLAN of one site to a VLAN of another, through a `vpn` link |
| `hostGroups` | `id`, `site`, `vlan`, `desk`, `count`, `namePattern`, `startIndex`, `role` (optional, default `workstation`); **v2**: `edr`, `itStaff`, `strongAuthentication` (all optional) |
| `hosts` | `id` (the host name), `site`, `vlan`, `desk`, `role`, `reachFromVlans` (optional); **v2**: `edr` (optional) |
| `accounts` | `id`, `kind` (`user`, `admin`, `service`), `privilege` (`standard`, `elevated`, `domain`), `hosts` (where the account is used); **v2**: `strongAuthentication` (optional) |
| `backups` | **v2**: `id`, `kind` (`online`, `offline`, `cloud`), `host` (the server that holds the copies, required when `online`), `covers` (host ids) |

`role` of a host is one of `workstation`, `server`, `domainController`, `backup`, `aiAgent`. An optional yes or no field that is absent means no.

- `activityWeight` is the share of the company activity of the site, relative to the others: at least 1. `utcOffsetHours` goes from -12 to 14.
- Exactly one site is the `headquarters`. `marketCritical` marks a site whose interruption moves the share price more.
- `itStaff` marks the workstations of the IT team. `strongAuthentication` says that a stolen password is not enough to use the account.
- A protocol is a technical name (`SMB`, `RDP`). A flow with no protocol cannot be closed by blocking one.

## Host groups

Workstations are declared by group, not one by one. A group makes `count` hosts, named by formatting `namePattern` with the numbers `startIndex`, `startIndex + 1` and so on. `PAR-WS-{0:000}` with `startIndex` 1 gives `PAR-WS-001`, `PAR-WS-002`... There is no randomness: the same file always gives the same hosts.

Servers and any host with a special part (a domain controller, the AI agent) are listed in `hosts`. In the model, listed hosts come first, then the hosts of each group in file order. Host names must be unique across both.

## Generated accounts

In a version 2 file, each workstation of a host group gets one account, not listed in the file: `usr-` followed by the host name, kind `user`, privilege `standard`, used on that host only. `strongAuthentication` comes from the group. These accounts come after those of `accounts`, whose ids may not start with `usr-`.

## Who can reach a host

The file describes the network at VLAN level. Links between individual hosts are not written: propagation derives them from the VLANs, the `routes` and the `interSiteFlows`. A flow goes one way. A flow between two sites stops when its link is cut. `reachFromVlans` is the exception for one host: when it is not empty, only these VLANs can reach the host (a server that only some VLANs may talk to). When it is empty, the routes and flows decide.

## Checks

`ItModelValidator` reports all the problems of a file at once, each with the path of the entry (`vlans[1].tag: 0 is outside 1 to 4094`). It checks that:

- ids are present and unique, and every reference points to an existing entry;
- a VLAN, a desk or a device used by a host or a device belongs to the same site as its user;
- VLAN tags, subnets and group counts are in range, and group name patterns are valid and give unique names;
- a route goes through a device attached to both VLANs;
- every site has at least one VLAN;
- in a version 2 file: every site has a weight and a time zone, one site is the headquarters, a flow between sites uses a `vpn` link with a gateway on each of its two VLANs, and a backup covers at least one host, on a server of role `backup` when it has one.

A file that fails a check is not loaded: `ItModelLoader.Load` returns the errors and no model.

## Files

`Assets/_Project/Data/Scenario/it-model.json` is the Orsea IT system, four sites and about 3,100 hosts. It is exported from the workbook of the exchange with the Cyber Security group, which lives outside this repository: change the workbook and export again rather than editing the file, or the next export loses the change. Its current values are a starting proposal that the group has not reviewed yet.

The files in `Assets/_Project/Tests/EditMode/Model/TestData/` are test data, one per version.
