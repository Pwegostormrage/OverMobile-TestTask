# Демо прилипающего лидерборда

Откройте сцену `Assets/Scenes/StickyLeaderboardDemo.unity` и запустите Play Mode.

Окно лидерборда сверстано заранее в сцене. Элементы списка создаются в runtime из prefab-ов:

- `Assets/_Game/Prefabs/Leaderboard/LeaderboardRow.prefab`
- `Assets/_Game/Prefabs/Leaderboard/LocalPlayerLeaderboardRow.prefab`

`ScrollView/Viewport/Content` намеренно пустой в Edit Mode. При старте `LeaderboardView` очищает контейнер и заполняет его строками из prefab-ов.

Когда строка локального игрока выходит за пределы viewport, `StickyLeaderboardPinning` показывает скрытую overlay-строку и прижимает ее к верхнему или нижнему краю viewport. Когда исходная строка снова видна в списке, overlay-строка скрывается.

Основные файлы:

- `LeaderboardView.cs` - ссылки на объекты сцены, создание строк из prefab-ов, демо-данные.
- `LeaderboardItemView.cs` - привязка rank, имени игрока и score к TMP-текстам.
- `StickyLeaderboardPinning.cs` - проверка world corners строки и viewport, логика прилипания сверху и снизу.
- `LeaderboardEntry.cs` - неизменяемая структура данных элемента лидерборда.
