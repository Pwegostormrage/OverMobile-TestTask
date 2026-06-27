using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class StickyLeaderboardPinning : MonoBehaviour
{
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private RectTransform _viewport;
    [SerializeField] private RectTransform _stickyLayer;
    [SerializeField] private LeaderboardItemView _trackedRow;
    [SerializeField] private LeaderboardItemView _stickyRow;

    [SerializeField] private float _edgeOffset;

    private readonly Vector3[] _viewportCorners = new Vector3[4];
    private readonly Vector3[] _rowCorners = new Vector3[4];

    private RectTransform _stickyRect;

    private UnityAction<Vector2> _scrollListener;

    private CanvasGroup _trackedCanvasGroup;

    private bool _initialized;

    public void Initialize(
        ScrollRect scrollRect,
        RectTransform viewport,
        RectTransform stickyLayer,
        LeaderboardItemView trackedRow,
        LeaderboardItemView stickyRow,
        float edgeOffset = 0f)
    {
        if (this._scrollRect != null && _scrollListener != null)
        {
            this._scrollRect.onValueChanged.RemoveListener(_scrollListener);
        }

        this._scrollRect = scrollRect;
        this._viewport = viewport;
        this._stickyLayer = stickyLayer;
        this._trackedRow = trackedRow;
        this._stickyRow = stickyRow;
        this._edgeOffset = edgeOffset;

        _stickyRect = stickyRow.RectTransform;
        _trackedCanvasGroup = trackedRow.GetComponent<CanvasGroup>();
        if (_trackedCanvasGroup == null)
        {
            _trackedCanvasGroup = trackedRow.gameObject.AddComponent<CanvasGroup>();
        }

        _initialized = true;
        stickyRow.gameObject.SetActive(false);
        SetTrackedRowVisible(true);

        _scrollListener = _ => Refresh();
        this._scrollRect.onValueChanged.AddListener(_scrollListener);
        Refresh();
    }

    private void OnDestroy()
    {
        if (_scrollRect != null && _scrollListener != null)
        {
            _scrollRect.onValueChanged.RemoveListener(_scrollListener);
        }

        SetTrackedRowVisible(true);
    }

    private void LateUpdate()
    {
        if (_initialized)
        {
            Refresh();
        }
    }

    public void Refresh()
    {
        if (!CanRefresh())
        {
            return;
        }

        Canvas.ForceUpdateCanvases();

        _viewport.GetWorldCorners(_viewportCorners);
        _trackedRow.RectTransform.GetWorldCorners(_rowCorners);

        float viewportBottom = _viewportCorners[0].y;
        float viewportTop = _viewportCorners[1].y;
        float viewportBottomLocal = _stickyLayer.InverseTransformPoint(new Vector3(0f, viewportBottom, 0f)).y;
        float viewportTopLocal = _stickyLayer.InverseTransformPoint(new Vector3(0f, viewportTop, 0f)).y;

        Vector3 rowBottomLeftLocal = _stickyLayer.InverseTransformPoint(_rowCorners[0]);
        Vector3 rowTopLeftLocal = _stickyLayer.InverseTransformPoint(_rowCorners[1]);
        Vector3 rowTopRightLocal = _stickyLayer.InverseTransformPoint(_rowCorners[2]);

        float rowTopLocal = rowTopLeftLocal.y;
        float rowHeightLocal = rowTopLeftLocal.y - rowBottomLeftLocal.y;
        float rowWidthLocal = rowTopRightLocal.x - rowTopLeftLocal.x;
        float rowCenterXLocal = (rowTopLeftLocal.x + rowTopRightLocal.x) * 0.5f;
        float minTopLocal = viewportBottomLocal + rowHeightLocal + _edgeOffset;
        float maxTopLocal = viewportTopLocal - _edgeOffset;

        float clampedTopLocal = Mathf.Clamp(rowTopLocal, minTopLocal, maxTopLocal);

        if (Mathf.Approximately(rowTopLocal, clampedTopLocal))
        {
            _stickyRow.gameObject.SetActive(false);
            SetTrackedRowVisible(true);
            return;
        }

        ShowAt(clampedTopLocal, rowCenterXLocal, rowWidthLocal, rowHeightLocal);
    }

    private bool CanRefresh()
    {
        return _scrollRect != null
            && _viewport != null
            && _stickyLayer != null
            && _trackedRow != null
            && _stickyRow != null
            && _trackedRow.gameObject.activeInHierarchy;
    }

    private void ShowAt(float topLocalPosition, float centerXLocal, float width, float height)
    {
        if (!_stickyRow.gameObject.activeSelf)
        {
            _stickyRow.CopyFrom(_trackedRow);
            _stickyRow.gameObject.SetActive(true);
        }

        SetTrackedRowVisible(false);

        float anchorX = Mathf.Lerp(_stickyLayer.rect.xMin, _stickyLayer.rect.xMax, 0.5f);
        float anchorY = _stickyLayer.rect.yMax;

        _stickyRect.SetAsLastSibling();

        _stickyRect.anchorMin = new Vector2(0.5f, 1f);
        _stickyRect.anchorMax = new Vector2(0.5f, 1f);
        _stickyRect.pivot = new Vector2(0.5f, 1f);
        _stickyRect.sizeDelta = new Vector2(width, height);
        _stickyRect.anchoredPosition = new Vector2(centerXLocal - anchorX, topLocalPosition - anchorY);
    }

    private void SetTrackedRowVisible(bool visible)
    {
        if (_trackedCanvasGroup == null)
        {
            return;
        }

        _trackedCanvasGroup.alpha = visible ? 1f : 0f;
        _trackedCanvasGroup.blocksRaycasts = visible;
        _trackedCanvasGroup.interactable = visible;
    }
}
