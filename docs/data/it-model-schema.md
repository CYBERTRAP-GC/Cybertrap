# IT model file

The IT model describes the company IT system: sites, VLANs, network devices, hosts and accounts. It is a JSON file read at start-up by `ItModelLoader` (`Cybertrap.Content`), which gives an immutable `ItModel` (`Cybertrap.Core.Model`). Decisions behind the shape: [record 0004](../decisions/0004-it-model-schema.md).

The file never holds game state. Whether a host is infected, which accounts a keylogger stole or what a site produces are decided while playing, from the scenario and the balance data.

## Reading rules

- Field names are written in camelCase. An unknown field is an error, because it is almost always a typo.
- Enum values are written as text (`"vpnGateway"`), never as numbers. A missing enum value is reported, not defaulted.
- Ids are strings, unique in their list. The loader gives each entity an integer index in the order of the file. Hosts and VLANs are compared by id, never by position in a list.
- Host names, VLAN names and subnets are content, not player text: they are not localized. Only the display name of a site goes through a localization key (`nameKey`).
- A file with a wrong `schemaVersion` is refused. The current version is `1`.

## Sections

| Section | Fields |
| ------- | ------ |
| `sites` | `id`, `nameKey` |
| `desks` | `id`, `site`, `zone`. A desk stands for a group of hosts on a floor (decision D9). |
| `vlans` | `id`, `site`, `tag` (1 to 4094, unique in the site), `subnet` (IPv4, for example `10.1.20.0/24`), `kind` (`users`, `servers`, `dmz`, `management`) |
| `devices` | `id`, `site`, `kind` (`router`, `firewall`, `vpnGateway`), `vlans` (the VLANs attached, all in the device site) |
| `links` | `id`, `kind` (`lan` or `vpn`), `from`, `to` (device ids). A `lan` link stays inside one site. A `vpn` link joins two `vpnGateway` devices of two different sites. |
| `routes` | `fromVlan`, `toVlan`, `via`: traffic allowed from one VLAN to another through a device attached to both |
| `hostGroups` | `id`, `site`, `vlan`, `desk`, `count`, `namePattern`, `startIndex`, `role` (optional, default `workstation`) |
| `hosts` | `id` (the host name), `site`, `vlan`, `desk`, `role`, `reachFromVlans` (optional) |
| `accounts` | `id`, `kind` (`user`, `admin`, `service`), `privilege` (`standard`, `elevated`, `domain`), `hosts` (where the account is used) |

`role` of a host is one of `workstation`, `server`, `domainController`, `backup`, `aiAgent`.

## Host groups

Workstations are declared by group, not one by one. A group makes `count` hosts, named by formatting `namePattern` with the numbers `startIndex`, `startIndex + 1` and so on. `PAR-WS-{0:000}` with `startIndex` 1 gives `PAR-WS-001`, `PAR-WS-002`... There is no randomness: the same file always gives the same hosts.

Servers and any host with a special part (a domain controller, the AI agent) are listed in `hosts`. In the model, listed hosts come first, then the hosts of each group in file order. Host names must be unique across both.

## Who can reach a host

The file describes the network at VLAN level. Links between individual hosts are not written: propagation derives them from the VLANs, the `routes` and the VPN `links`. `reachFromVlans` is the exception for one host: when it is not empty, only these VLANs can reach the host (a server that only some VLANs may talk to). When it is empty, the routes decide.

## Checks

`ItModelValidator` reports all the problems of a file at once, each with the path of the entry (`vlans[1].tag: 0 is outside 1 to 4094`). It checks that:

- ids are present and unique, and every reference points to an existing entry;
- a VLAN, a desk or a device used by a host or a device belongs to the same site as its user;
- VLAN tags, subnets and group counts are in range, and group name patterns are valid and give unique names;
- a route goes through a device attached to both VLANs;
- every site has at least one VLAN.

A file that fails a check is not loaded: `ItModelLoader.Load` returns the errors and no model.

## Not in version 1

Accounts of ordinary users (needed for keyloggers, US10), backup state, site time zones and activity weights. They are added with a new `schemaVersion` when their task needs them.

The only sample file is test data (`Assets/_Project/Tests/EditMode/Model/TestData/it-model.test-data.json`). The Orséa file with the four real sites is task T033, and the Cyber Security group reviews its topology first.
