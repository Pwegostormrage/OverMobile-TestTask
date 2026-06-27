# Sticky Leaderboard Demo

Open `Assets/Scenes/StickyLeaderboardDemo.unity` and enter Play Mode.

The leaderboard window is authored in the scene. Runtime list items are spawned from prefabs:

- `Assets/_Game/Prefabs/Leaderboard/LeaderboardRow.prefab`
- `Assets/_Game/Prefabs/Leaderboard/LocalPlayerLeaderboardRow.prefab`

`ScrollView/Viewport/Content` is intentionally empty in Edit Mode. `LeaderboardView` clears it on start and fills it from the prefabs.

The local player row is rank 8 (`Timelord`). When the source row leaves the viewport, `StickyLeaderboardPinning` displays a hidden overlay row clamped to the top or bottom viewport edge. When the source row is visible, the overlay row is hidden.

Main files:

- `LeaderboardView.cs` - scene references, prefab spawning, demo data.
- `LeaderboardItemView.cs` - TMP binding for rank, player name, and score.
- `StickyLeaderboardPinning.cs` - viewport/world-corner checks and top/bottom pinning.
- `LeaderboardEntry.cs` - immutable entry data.
