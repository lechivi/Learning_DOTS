using System;
using UnityEngine;

public class UnitSelectionManagerUI : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private RectTransform _selectionAreaRectTrans;

    private void Start()
    {
        UnitSelectionManager.Instance.OnSelectionAreaStart += UnitSelectionManager_OnSelectionAreaStart;
        UnitSelectionManager.Instance.OnSelectionAreaEnd += UnitSelectionManager_OnSelectionAreaEnd;

        DisableSelectionArea();
    }

    private void OnDestroy()
    {
        if (UnitSelectionManager.Instance)
        {
            UnitSelectionManager.Instance.OnSelectionAreaStart -= UnitSelectionManager_OnSelectionAreaStart;
            UnitSelectionManager.Instance.OnSelectionAreaEnd -= UnitSelectionManager_OnSelectionAreaEnd;
        }
    }

    private void Update()
    {
        if (!IsSelectionAreaActive()) return;

        UpdateVisual();
    }

    private bool IsSelectionAreaActive()
    {
        return _selectionAreaRectTrans.gameObject.activeSelf;
    }

    private void EnableSelectionArea()
    {
        _selectionAreaRectTrans.gameObject.SetActive(true);
    }

    private void DisableSelectionArea()
    {
        _selectionAreaRectTrans.gameObject.SetActive(false);
    }

    private void ResetVisual()
    {
        _selectionAreaRectTrans.anchoredPosition = Vector2.zero;
        _selectionAreaRectTrans.sizeDelta = Vector2.zero;
    }

    private void UpdateVisual()
    {
        Rect selectionAreaRect = UnitSelectionManager.Instance.GetSelectionAreaRect();
        float canvasScale = _canvas.transform.localScale.x;
        _selectionAreaRectTrans.anchoredPosition = new Vector2(selectionAreaRect.x, selectionAreaRect.y) / canvasScale;
        _selectionAreaRectTrans.sizeDelta = new Vector2(selectionAreaRect.width, selectionAreaRect.height) / canvasScale;
    }

    private void UnitSelectionManager_OnSelectionAreaStart(object sender, EventArgs e)
    {
        ResetVisual();
        EnableSelectionArea();
    }

    private void UnitSelectionManager_OnSelectionAreaEnd(object sender, EventArgs e)
    {
        DisableSelectionArea();
    }
}