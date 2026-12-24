# Credits

This repository publishes one unofficial compatibility add-on:
**Патч Isekai Portals и Multiplayer** (`isekaidungeons.multiplayer`).

The add-on is written by [ZanozaDisgord](https://github.com/ZanozaDisgord).
It exists so other people's mods can run together in multiplayer. Those mods
remain the work of their authors.

## This add-on

| Role | Name | Link |
| --- | --- | --- |
| Author of this compatibility patch | ZanozaDisgord | https://github.com/ZanozaDisgord |

## Mods this patch depends on

| Work | Author | Where |
| --- | --- | --- |
| ISEKAI DUNGEONS ADD-ON - Isekai RPG Leveling | Poupun, Jelly Creative | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3813394602), [GitHub source snapshot](https://github.com/Poupun/IsekaiDungeons) |
| ISEKAI RPG LEVELING | Jelly Creative, published on Steam as POUPUN | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3657580708) |
| RimWorld Multiplayer | General1337 | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3825809806), [compatibility repository](https://github.com/General1337/RimworldMP-Compatibility) |
| Harmony | Andreas Pardeike | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), [GitHub](https://github.com/pardeike/Harmony) |
| RimWorld | Ludeon Studios | https://rimworldgame.com |

Poupun's GitHub profile lists the name Julien Salgues. The dungeon add-on's
own `About.xml` credits the author as **Poupun** and the description says
**Made by Jelly Creative**. Isekai RPG Leveling's `About.xml` credits
**Jelly Creative**. Steam Workshop lists both mods under **POUPUN**.

## Library shipped with this add-on

`Assemblies/RimworldMultiplayer.Api.v11.dll` is the public RimWorld Multiplayer
API. The compatibility project asks add-ons to ship that DLL.

- Copyright: Rimworld Multiplayer contributors, 2026
- License: MIT, copied in [Licenses/RimworldMultiplayer.Api-MIT.txt](Licenses/RimworldMultiplayer.Api-MIT.txt)
- Source: https://github.com/General1337/RimworldMP-Compatibility/tree/main/src/RimworldMultiplayer.Api
- Maintainer of RimWorld Multiplayer: General1337

Harmony is loaded from the Harmony mod. This repository does not ship Harmony.

## What this repository does not claim

- It does not relicense Isekai Dungeons, Isekai RPG Leveling, RimWorld Multiplayer, Harmony, or RimWorld.
- It does not include their source code, textures, sounds, or translations.
- The dungeon patch looks up Isekai Dungeons types by name at runtime. It does not reference or copy that mod's assembly.
- RimWorld Multiplayer by General1337 is a separate project from other RimWorld multiplayer mods. This add-on targets General1337's RimWorld 1.7 mod.

## Кредиты

Этот репозиторий — неофициальный патч совместимости **ZanozaDisgord**.
Чужие моды остаются работой их авторов.

- **Патч:** [ZanozaDisgord](https://github.com/ZanozaDisgord)
- **ISEKAI DUNGEONS ADD-ON:** Poupun / Jelly Creative — [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3813394602), [исходники](https://github.com/Poupun/IsekaiDungeons)
- **ISEKAI RPG LEVELING:** Jelly Creative, в Workshop автор указан как POUPUN — [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3657580708)
- **RimWorld Multiplayer:** General1337 — [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3825809806), [репозиторий совместимости](https://github.com/General1337/RimworldMP-Compatibility)
- **Библиотека API мультиплеера:** Rimworld Multiplayer contributors, лицензия MIT
- **Harmony:** Andreas Pardeike — [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), [GitHub](https://github.com/pardeike/Harmony)
- **RimWorld:** Ludeon Studios. Патч неофициальный и не связан с Ludeon.
