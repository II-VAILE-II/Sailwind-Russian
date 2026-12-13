# Sailwind Russian

Неофициальный русификатор для **Sailwind 1.0.2** на Windows x64. Переводит меню, предметы, диалоги, торговлю и учебники. **F2** переключает русский и английский с сохранением выбора. Рядом с футами и милями в поддерживаемых строках появляются метры и километры. Например, 10 футов (3,048 м) и 3 морские мили (5,556 км).

[Скачать релиз](https://github.com/II-VAILE-II/Sailwind-Russian/releases/latest) · [Изменения / Changelog](CHANGELOG.md) · [English](#english)

## Какой архив скачать

Закрой игру. В разделе **Assets** на странице релиза выбери один ZIP. Пункты **Source code** предназначены для разработки.

| Установка | Нужный файл |
| --- | --- |
| Обычная игра из Steam без загрузчика | [Sailwind-Russian-1.0.2-Windows-x64.zip](https://github.com/II-VAILE-II/Sailwind-Russian/releases/download/v1.0.2/Sailwind-Russian-1.0.2-Windows-x64.zip) |
| Уже установлен BepInEx 5 для Unity Mono | [Sailwind-Russian-1.0.2-BepInEx.zip](https://github.com/II-VAILE-II/Sailwind-Russian/releases/download/v1.0.2/Sailwind-Russian-1.0.2-BepInEx.zip) |
| Thunderstore Mod Manager | [Local-SailwindRussian-1.0.2.zip](https://github.com/II-VAILE-II/Sailwind-Russian/releases/download/v1.0.2/Local-SailwindRussian-1.0.2.zip) |

### Steam с нуля

1. В библиотеке Steam нажми правой кнопкой на Sailwind → **Управление → Просмотреть локальные файлы**. Найди папку с `Sailwind.exe`.
2. Распакуй **содержимое** Windows-x64.zip в эту папку. Рядом с игрой должны лежать `winhttp.dll`, `doorstop_config.ini` и папка `BepInEx`. Если загрузчик уже есть, перейди к следующему варианту.
3. Запусти игру обычной кнопкой в Steam. Первый запуск создаёт конфигурацию. При необходимости нажми F2.

### Если BepInEx уже есть

Нужен BepInEx 5 для Unity Mono x64. Сборка ориентирована на 5.4.23.5. Перед обновлением сделай копию прежних файлов русификатора вне папки игры.

1. Распакуй BepInEx.zip в папку с `Sailwind.exe`. Разреши объединить папки и заменить файлы предыдущей версии перевода. Не вкладывай папку BepInEx в другую BepInEx.
2. Проверь три части мода. Они перечислены ниже. Рядом с DLL плагина должны находиться словарь и папка Textures. Не переноси одну DLL отдельно.
3. Запусти игру обычным способом. Для обновления этой установки используй тот же вариант архива.

```text
Sailwind.exe
BepInEx/
  core/Sailwind.Russian.Core.dll
  patchers/Sailwind.Russian.Patcher.dll
  plugins/SailwindRU/
    Sailwind.Russian.dll
    dictionary.lang
    Textures/
```

### Thunderstore Mod Manager — импорт локального мода

1. Скачай **Local-SailwindRussian-1.0.2.zip**. Оставь имя и сам ZIP без изменений.
2. Выбери **Sailwind** в Thunderstore. Создай профиль через **Create new** или выбери существующий и нажми **Select profile**. Команда **Import / Update** на экране профилей предназначена для целых профилей.
3. В **Get mods** установи **BepInExPack** от BepInEx версии 5.4.2305, если его ещё нет. Проверь его в **My mods**.
4. Открой **Settings → Profile → Import local mod**. Вкладку можно заменить поиском по словам `Import local mod` в Settings. Нажми **Select file** и выбери скачанный ZIP.
5. Проверь имя `SailwindRussian`, автора `Local` и версию `1.0.2`. Подтверди **Import local mod**.
6. В **My mods** проверь, что **SailwindRussian** включён. Запускай **Modded** из этого профиля. Обычная кнопка Steam использует отдельную установку.
7. Для обновления скачай новый локальный ZIP и повтори импорт в том же профиле. Убедись, что осталась одна активная копия. Если мод уже размещён вручную, сначала сохрани копию старых файлов и убери старую установку из этого профиля.

### Язык, проверка и удаление

- F2 меняет язык. После первого запуска при закрытой игре можно изменить `Russian = true` на `Russian = false` в `BepInEx/config/local.sailwind.russian.cfg`.
- Для проверки открой `BepInEx/LogOutput.log` и найди `Sailwind — Русский язык` и `Language: RU`. В Thunderstore путь к файлам профиля открывается через **Settings → Browse profile folder**.
- Если открывается английское меню, проверь F2, активный профиль, путь распаковки и наличие всех трёх DLL. Если пропали иллюстрации, проверь файлы PNG и .regions в Textures. На время проверки отключи другие переводчики.
- В Thunderstore отключи или удали мод через **My mods**. При ручной установке закрой игру и убери из BepInEx только две DLL из core и patchers, указанные выше, и папку plugins/SailwindRU. Другим модам может требоваться загрузчик.
- Целевая сборка Steam 27229928. Новый способ отображения иллюстраций ещё требует проверки в игре. Совместимость с более поздними версиями не подтверждена.

## English

Unofficial Russian translation for **Sailwind 1.0.2**, Windows x64. Press **F2** to switch languages. Supported distances include metric equivalents. The mod uses illustrations from your installed copy of Sailwind.

Choose **one** ZIP from [Releases](https://github.com/II-VAILE-II/Sailwind-Russian/releases/latest) and close the game before installing.

- **Clean Steam install.** Extract the contents of the Windows-x64 ZIP next to `Sailwind.exe`. It includes the Mono x64 loader. Start from Steam.
- **Existing BepInEx 5 Mono.** Merge the BepInEx ZIP into the game root. Keep the core library, preloader patcher, plugin, dictionary and Textures together in the layout shown above.
- **Thunderstore Mod Manager.** Select Sailwind and a profile. Install BepInExPack 5.4.2305. Go to **Settings → Profile → Import local mod → Select file**. Choose the unopened Local-SailwindRussian ZIP, check the name and version, and confirm **Import local mod**. Enable it in **My mods** and start **Modded**. Use the same process for updates. Avoid duplicate installations.
- Check `BepInEx/LogOutput.log` for `Language: RU`. Set `Russian = false` in `BepInEx/config/local.sailwind.russian.cfg` for English. To uninstall, use the manager or remove only the three mod components shown above. The new illustration rendering path still needs an in-game check.

## Build

Windows, .NET SDK, Python 3.10+ with Pillow, Georgia fonts, a local copy of Sailwind and BepInEx 5.4.23.5. Tested build environment uses .NET SDK 10.0.401, Python 3.12 and Pillow 13.0.0. Run in PowerShell from the repository root.

```powershell
.\build.ps1 -Game "D:\SteamLibrary\steamapps\common\Sailwind"
```

Use `-Loader` for a separate folder containing BepInEx. The default build creates the mod-only and local-import ZIPs under `out/`. For a full Windows ZIP, supply a clean loader folder and `-Notices` pointing to the six license texts listed in `tools/release.py`. Check the loader versions before distribution. The build does not launch the game or modify its installation.

The JSON files contain the translation tables. Exact source strings longer than 100 characters use `sha256:` followed by the lowercase hex digest of the uppercased UTF-8 source string. The order of patterns and fragments matters.

## License

[MIT](LICENSE) covers the original mod code and tools. Sailwind and the bundled third-party components remain the property of their respective owners. The Windows ZIP includes third-party notices and a link to the corresponding Doorstop source.
