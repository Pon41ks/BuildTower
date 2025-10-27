using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private TowerManager _towerManager;
        private ScrollRect _scrollRect;

        private Canvas _canvas;
        private RectTransform _rectTransform;
        private Vector2 _startPosition;

        private bool createdFromTowerManager;

        public void Initialize(TowerManager towerManager, bool value)
        {
            createdFromTowerManager = value;
            _towerManager = towerManager;
            _canvas = GetComponentInParent<Canvas>();
            _rectTransform = GetComponent<RectTransform>();
            _scrollRect = GetComponentInParent<ScrollRect>();
        }

        private GameObject _dragPreview;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (createdFromTowerManager) return;
            _startPosition = _rectTransform.anchoredPosition;
            if (_scrollRect != null)
                _scrollRect.enabled = false;
            
            _dragPreview = Instantiate(_rectTransform.gameObject, _rectTransform.parent);
            
            _dragPreview.GetComponent<DragHandler>().Initialize(_towerManager, false);
            _dragPreview.GetComponent<RectTransform>().SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (createdFromTowerManager)
            {
                Vector2 localPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _rectTransform.GetComponent<RectTransform>().parent as RectTransform,
                    eventData.position,
                    _canvas.worldCamera,
                    out localPoint);

                _rectTransform.GetComponent<RectTransform>().anchoredPosition = localPoint;

            }
            else
            {
                if (_canvas == null || _dragPreview == null) return;

                Vector2 localPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _dragPreview.GetComponent<RectTransform>().parent as RectTransform,
                    eventData.position,
                    _canvas.worldCamera,
                    out localPoint);

                _dragPreview.GetComponent<RectTransform>().anchoredPosition = localPoint;

            }
            
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_scrollRect != null)
                _scrollRect.enabled = true;

            Vector2 worldPosition = eventData.position;

            if (_towerManager.TryRemoveCubeFromTower(_rectTransform, worldPosition))
            {
                Destroy(_dragPreview);
                return;
            }
            
            if (_rectTransform != null)
            {
                _towerManager.PlaceCube(_rectTransform, worldPosition, createdFromTowerManager);
            }
            
            Destroy(_dragPreview);
        }
    }
}
