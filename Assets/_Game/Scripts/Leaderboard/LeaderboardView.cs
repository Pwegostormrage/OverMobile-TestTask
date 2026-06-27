using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class LeaderboardView : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private RectTransform _viewport;
    [SerializeField] private RectTransform _content;
    [SerializeField] private RectTransform _stickyLayer;
    [SerializeField] private LeaderboardItemView _stickyRow;
    [SerializeField] private StickyLeaderboardPinning _stickyPinning;

    [Header("Prefabs")]
    [SerializeField] private LeaderboardItemView _rowPrefab;
    [SerializeField] private LeaderboardItemView _localPlayerRowPrefab;

    [Header("Demo Data")]
    [SerializeField, Min(1)] private int _entriesCount = 60;
    [SerializeField, Min(1)] private int _localPlayerRank = 8;

    private readonly List<LeaderboardItemView> spawnedRows = new List<LeaderboardItemView>();

    private void Start()
    {
        AutoWireSceneReferences();
        Populate();
    }

    [ContextMenu("Populate")]
    public void Populate()
    {
        if (!CanPopulate())
        {
            Debug.LogError("LeaderboardView is not configured.", this);
            return;
        }

        ClearContent();

        IReadOnlyList<LeaderboardEntry> entries = CreateData();

        LeaderboardItemView trackedRow = null;

        for (int i = 0; i < entries.Count; i++)
        {
            LeaderboardItemView prefab = entries[i].IsLocalPlayer ? _localPlayerRowPrefab : _rowPrefab;
            LeaderboardItemView row = Instantiate(prefab, _content);

            row.name = entries[i].IsLocalPlayer ? "Local Player Row" : "Leaderboard Row " + entries[i].Rank;
            row.gameObject.SetActive(true);
            row.Bind(entries[i]);

            spawnedRows.Add(row);

            if (entries[i].IsLocalPlayer)
            {
                trackedRow = row;
            }
        }

        if (trackedRow == null)
        {
            Debug.LogError("Local player row was not found in leaderboard data.", this);
            return;
        }

        if (_stickyRow == null)
        {
            _stickyRow = Instantiate(_localPlayerRowPrefab, _stickyLayer);
            _stickyRow.name = "Sticky Local Player Row";
        }

        Canvas.ForceUpdateCanvases();

        _stickyRow.CopyFrom(trackedRow);
        _stickyRow.gameObject.SetActive(false);
        _stickyPinning.Initialize(_scrollRect, _viewport, _stickyLayer, trackedRow, _stickyRow);

        Canvas.ForceUpdateCanvases();

        _scrollRect.verticalNormalizedPosition = 1f;
        _stickyPinning.Refresh();
    }

    private void AutoWireSceneReferences()
    {
        if (_scrollRect == null)
        {
            Transform scrollView = transform.Find("ScrollView");
            _scrollRect = scrollView != null ? scrollView.GetComponent<ScrollRect>() : GetComponentInChildren<ScrollRect>(true);
        }

        if (_scrollRect != null)
        {
            _viewport = _viewport != null ? _viewport : _scrollRect.viewport;
            _content = _content != null ? _content : _scrollRect.content;
        }

        if (_viewport == null && _scrollRect != null)
        {
            _viewport = _scrollRect.transform.Find("Viewport") as RectTransform;
        }

        if (_content == null && _viewport != null)
        {
            _content = _viewport.Find("Content") as RectTransform;
        }

        if (_stickyLayer == null && _scrollRect != null)
        {
            _stickyLayer = _scrollRect.transform.Find("Sticky Overlay Layer") as RectTransform;
        }

        if (_stickyLayer == null && _scrollRect != null && _viewport != null)
        {
            _stickyLayer = CreateStickyLayer(_scrollRect.transform, _viewport);
        }

        if (_stickyPinning == null)
        {
            _stickyPinning = GetComponent<StickyLeaderboardPinning>();
            if (_stickyPinning == null)
            {
                _stickyPinning = gameObject.AddComponent<StickyLeaderboardPinning>();
            }
        }

        if (_stickyRow == null && _stickyLayer != null)
        {
            Transform existingStickyRow = _stickyLayer.Find("Sticky Local Player Row");
            if (existingStickyRow != null)
            {
                _stickyRow = existingStickyRow.GetComponent<LeaderboardItemView>();
            }
        }
    }

    private void ClearContent()
    {
        for (int i = spawnedRows.Count - 1; i >= 0; i--)
        {
            if (spawnedRows[i] != null)
            {
                Destroy(spawnedRows[i].gameObject);
            }
        }

        spawnedRows.Clear();

        if (_content == null)
        {
            return;
        }

        for (int i = _content.childCount - 1; i >= 0; i--)
        {
            Destroy(_content.GetChild(i).gameObject);
        }
    }

    private IReadOnlyList<LeaderboardEntry> CreateData()
    {
        List<LeaderboardEntry> entries = new List<LeaderboardEntry>(_entriesCount);

        string[] names =
        {
            "GladFox", "Player23547", "OverLM", "Mishgun", "Player23967", "Player23405", "Bowman", "Timelord",
            "Player23864", "Player26690", "Player31604", "Player10737", "Player31763", "Tian256", "Player15291"
        };

        int[] scores = { 3448, 2076, 1635, 1587, 1531, 1146, 1102, 1025, 953, 910, 902, 901, 883, 859, 853 };

        for (int rank = 1; rank <= _entriesCount; rank++)
        {
            int score = rank <= scores.Length ? scores[rank - 1] : Mathf.Max(120, 840 - rank * 11);
            string playerName = rank <= names.Length ? names[rank - 1] : "Player" + (10000 + rank * 913 % 89999);
            entries.Add(new LeaderboardEntry(rank, playerName, score, Mathf.Clamp(16 - rank / 2, 1, 15), rank == _localPlayerRank));
        }

        return entries;
    }

    private bool CanPopulate()
    {
        return _scrollRect != null
            && _viewport != null
            && _content != null
            && _stickyLayer != null
            && _stickyRow != null
            && _stickyPinning != null
            && _rowPrefab != null
            && _localPlayerRowPrefab != null;
    }

    private static RectTransform CreateStickyLayer(Transform parent, RectTransform viewport)
    {
        GameObject layerObject = new GameObject("Sticky Overlay Layer", typeof(RectTransform));

        RectTransform layer = layerObject.GetComponent<RectTransform>();

        layer.SetParent(parent, false);

        layer.anchorMin = viewport.anchorMin;
        layer.anchorMax = viewport.anchorMax;
        layer.offsetMin = viewport.offsetMin;
        layer.offsetMax = viewport.offsetMax;
        layer.pivot = viewport.pivot;

        layer.SetAsLastSibling();

        return layer;
    }
}
