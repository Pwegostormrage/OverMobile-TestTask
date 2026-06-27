using TMPro;
using UnityEngine;

public sealed class LeaderboardItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _rankText;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _scoreText;

    private LeaderboardEntry _entry;

    public LeaderboardEntry Entry => _entry;
    public RectTransform RectTransform => (RectTransform)transform;

    private void Awake()
    {
        CacheReferences();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        CacheReferences();
    }
#endif

    public void Bind(LeaderboardEntry entry)
    {
        CacheReferences();
        this._entry = entry;

        if (_rankText != null)
        {
            _rankText.text = entry.Rank.ToString();
        }

        if (_nameText != null)
        {
            _nameText.text = entry.PlayerName;
        }

        if (_scoreText != null)
        {
            _scoreText.text = entry.Score.ToString();
        }
    }

    public void CopyFrom(LeaderboardItemView source)
    {
        Bind(source.Entry);
    }

    private void CacheReferences()
    {
        if (_rankText == null)
        {
            Transform rank = transform.Find("Level/Text_Level");
            if (rank != null)
            {
                _rankText = rank.GetComponent<TMP_Text>();
            }
        }

        if (_nameText == null)
        {
            Transform playerName = transform.Find("Text_Name");
            if (playerName != null)
            {
                _nameText = playerName.GetComponent<TMP_Text>();
            }
        }

        if (_scoreText == null)
        {
            Transform score = transform.Find("Text_Name (1)");
            if (score != null)
            {
                _scoreText = score.GetComponent<TMP_Text>();
            }
        }
    }
}
