# Asset and license registry

The inventory of every third-party asset in the repository, and of what the team made (task T014). It answers one question: *what do we use, and under which license?* It feeds the license audit (T166) and the credits screen (T177). Choosing assets happens in [`ASSET_NEEDS.md`](ASSET_NEEDS.md), not here.

The repository is public: a license must allow redistribution (see [`CONTRIBUTING.md`](../CONTRIBUTING.md)). Third-party packs go in `Assets/ThirdParty/<pack name>/`, assets made by the team in `Assets/_Art/<type>/` (see [`CONVENTIONS.md`](../CONVENTIONS.md)). Formats, budgets and import settings: [`ASSET_PIPELINE.md`](ASSET_PIPELINE.md).

## What gets a line

- **A pack folder, unmodified**: one line for the folder. Only the files the game uses are kept in it, so the folder is the unit.
- **A file the team modified**: one line per file, in `Assets/_Art/`, with the original pack in the *Pack* column. The unmodified original keeps its folder line.
- **A file the team made**: one line per file, in the section below.

No file without a source and a license at the freeze. The line is written in the same PR as the files. Write the license by its exact name and version (`CC0 1.0`, `CC BY 3.0`, `MIT`, `SIL OFL 1.1`). When the license asks for a credit, write the credit text to display in the last column.

## Third-party assets in the repository

_None yet._

| Path | Pack | Author | License | Link | Date added | Modified (yes/no) | Credit to display |
| ---- | ---- | ------ | ------- | ---- | ---------- | ----------------- | ----------------- |

## Assets made by the team

Same columns, with the author and a license chosen by the team. The project license is still to be decided (see the README): until then these files carry the license of the repository.

| Path | Pack | Author | License | Link | Date added | Modified (yes/no) | Credit to display |
| ---- | ---- | ------ | ------- | ---- | ---------- | ----------------- | ----------------- |
| `Assets/_Art/3D/T_Palette.png` | none (generated from `UITheme.asset` by `Cybertrap > Art > Build palette texture`) | CYBERTRAP team | project license (to be decided) | none | 2026-12-21 | no | none |
