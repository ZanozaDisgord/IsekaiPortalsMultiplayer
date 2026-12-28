# Патч Isekai Portals и Multiplayer

[Выход из башни, восстановление этажей и проверки на копии №47](docs/tower-v14.md)

Открытый исходный код неофициального патча совместимости для RimWorld 1.7.

Патч нужен, чтобы **ISEKAI DUNGEONS ADD-ON** работал в **Rimworld Multiplayer** на RimWorld 1.7. Имя мода постоянное: при обновлении замените файлы в той же папке `Mods`. Хост считает добычу, двигает отряды башни и глубоких подземелий, открывает рулетку сундуков индивидуально для того игрока, чья пешка открыла сундук (без паузы для остальных), и оставляет камеру и титульную карточку на стороне каждого игрока.

Репозиторий: https://github.com/ZanozaDisgord/IsekaiPortalsMultiplayer

Лицензия этого патча: [MIT](LICENSE). Авторы исходных модов и библиотеки указаны в [CREDITS.md](CREDITS.md).

## Авторы

| Работа | Автор |
| --- | --- |
| Этот патч | [ZanozaDisgord](https://github.com/ZanozaDisgord) |
| ISEKAI DUNGEONS ADD-ON - Isekai RPG Leveling | Poupun / Jelly Creative. [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3813394602), [исходники](https://github.com/Poupun/IsekaiDungeons) |
| ISEKAI RPG LEVELING | Jelly Creative, в Workshop — POUPUN. [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3657580708) |
| RimWorld Multiplayer | General1337. [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3825809806) |
| Rimworld Multiplayer API | Rimworld Multiplayer contributors, MIT. [Исходники API](https://github.com/General1337/RimworldMP-Compatibility) |
| Harmony | Andreas Pardeike. [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), [GitHub](https://github.com/pardeike/Harmony) |
| RimWorld | Ludeon Studios. Патч неофициальный |

Полный список и оговорки: [CREDITS.md](CREDITS.md) и [NOTICE](NOTICE).

## Зависимости


Порядок загрузки:

1. Harmony
2. Isekai RPG Leveling
3. Isekai Dungeons
4. Rimworld Multiplayer
5. Этот мод

Одинаковая сборка нужна хосту и каждому игроку.

## Сборка

Нужен .NET SDK 10. Из корня мода:

```bash
dotnet build Source -c Release
```

NuGet подтянет ссылки RimWorld 1.7 и Harmony. DLL появится в `Assemblies/`. Рядом уже лежит `RimworldMultiplayer.Api.v11.dll` из проекта совместимости RimWorld Multiplayer. Эту библиотеку нужно оставлять рядом со сборкой патча.

## Установка

Склонируйте репозиторий, выполните сборку и положите папку в `Mods` RimWorld. Папка называется `IsekaiPortalsMultiplayer`. При следующем обновлении замените эту папку новой сборкой с тем же именем. В списке модов включите патч после Isekai Dungeons и Rimworld Multiplayer. Включите отдельные колонии и асинхронное время.

## v13

Перед сохранением настроек загона патч снимает разделы закрытых карт. Иначе второй живой этаж башни упирает список ColonyTogether в 1024 раздела, снимок входа падает и гости не заходят. Подробности: [docs/ranch-join-snapshot.md](docs/ranch-join-snapshot.md).

Автопроверка без запуска игры:

```bash
dotnet run --project Tests -c Release
```

## v11

Обычные подземелья получили асинхронные часы и приказы движения для мобилизованных животных. При загрузке патч восстанавливает потерянные связи карт с порталами.

## Что работает в v10

- **Движение гостей (ПКМ, одна или несколько пешек, Shift-очередь):** команды движения и пункты контекстного меню на этажах башни и глубоких подземелий уходят хосту напрямую через локальный триггер (без ошибки «Это изменилось раньше, чем ваш выбор дошёл до хоста»).
- **Выход и лестницы без зависания «Продолжить путь»:** гизмо и пункты ПКМ-меню у `Building_TowerExit`, `Building_TowerStair` и `Building_MultiFloorStair` у гостей уходят напрямую хосту. Если другой мод пытается открыть сломанное окно «Продолжить путь» (`Dialog_FormCaravan`) на этаже башни, патч перехватывает его и безопасно выводит отряд на карту мира, возвращая камеру гостя к его каравану.
- **Индивидуальная прокрутка сундуков (кейсов):** каждый игрок (и хост, и гости) крутит полноценную рулетку `Window_TreasureReel` для сундуков, которые открыла его пешка, без паузы у других игроков. Хост заранее считает награду, отправляет полосу карточек владельцу пешки и выдаёт предмет после завершения прокрутки (или автоматически при выходе с этажа / отключении игрока).
- **Синхронизация параллельных экспедиций:** `Ctrl+T` для отдельного входа с 1 этажа или приглашения союзной колонии; состояние экспедиций мгновенно синхронизируется клиентам.
- **Асинхронные часы:** этажи башни и глубоких подземелий тикают независимо от карты, которую сейчас смотрит хост.
- **Загрузка сохранения:** если пешка осталась в портале или на этаже башни, после загрузки карте возвращается её карманный родитель и снова включаются тики, чтобы отряд мог ходить.
- **Автофарм:** в башне и портальном подземелье автофарм бьёт враждебных мобов. Пешки и животные игровых колоний, а также пешки союзных фракций, целями не становятся. Пока на этаже есть живая пешка колонии, этаж не закрывается как брошенный. Час пустого этажа считается по мировым часам, а не по скачущему тику этажа. Если последняя пешка погибла, тело и вещи возвращаются на карту колонии.

## Диагностика

Если что-то пойдёт не так, проверьте `Player.log` хоста и гостя по строкам `Tower v10`, `Tower walk v10`, `Floor v10`, `Treasure v10`.

Подробный план лежит в `PLAN.md`.

## English

This is the public source of an unofficial RimWorld 1.7 compatibility add-on by [ZanozaDisgord](https://github.com/ZanozaDisgord). It makes Isekai Dungeons work with General1337's RimWorld Multiplayer.

The add-on code in this repository is MIT-licensed. Isekai Dungeons, Isekai RPG Leveling, RimWorld Multiplayer, Harmony, and RimWorld stay under their own authors and licenses. Credits are in [CREDITS.md](CREDITS.md).

Build with .NET SDK 10:

```bash
dotnet build Source -c Release
dotnet run --project Tests -c Release
```

The ranch prune is described in [docs/ranch-join-snapshot.md](docs/ranch-join-snapshot.md).

Install the `IsekaiPortalsMultiplayer` folder for the host and every player, after Harmony, Isekai RPG Leveling, Isekai Dungeons, and RimWorld Multiplayer.

[Восстановление подземелий при загрузке мира](docs/pocket-repair-world-loading.md)
