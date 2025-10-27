using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Core;
using Zenject;
using UI;
using Unity.VisualScripting.FullSerializer;

public class TowerManager : MonoBehaviour
{
    [SerializeField] private RectTransform towerArea;
    [SerializeField] private RectTransform holeArea;
    [SerializeField] private float placeDuration = 0.5f;

    private List<RectTransform> _towerStack = new();
    private UIManager _uiManager;
    private SaveManager _saveManager;
    private GameConfig _config;

    [Inject]
    public void Construct(UIManager ui, SaveManager save, GameConfig gameConfig)
    {
        _config = gameConfig;
        _uiManager = ui;
        _saveManager = save;
    }

    private void Start()
    {
        LoadTower();
    }

    private void LoadTower()
    {
        var savedCubes = _saveManager.LoadTowerState(_config);
        if (savedCubes == null) return;
        foreach (var (sprite, position) in savedCubes)
        {
            var cubeObj = new GameObject("Cube", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UI.DragHandler));
            var cubeRect = cubeObj.GetComponent<RectTransform>();
            cubeRect.SetParent(transform);
            cubeRect.sizeDelta = new Vector2(170,170);
            cubeRect.anchoredPosition = position;
            cubeRect.localScale = Vector3.one;

            var img = cubeObj.GetComponent<UnityEngine.UI.Image>();
            img.sprite = sprite;

            cubeObj.GetComponent<UI.DragHandler>().Initialize(this, true);
            _towerStack.Add(cubeRect);
        }
    }

    public bool TryRemoveCubeFromTower(RectTransform cube, Vector2 dropPosition)
    {

        if (_towerStack.Count == 0) return false;


        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(dropPosition.x, dropPosition.y, Camera.main.nearClipPlane));
        Vector2 localPos = holeArea.InverseTransformPoint(worldPos);
        
        Vector3[] corners = new Vector3[4];
        holeArea.GetWorldCorners(corners);
        
        Vector3 worldMin = corners[0];
        Vector3 worldMax = corners[2];
        
        Vector2 screenMin = Camera.main.WorldToScreenPoint(worldMin);
        Vector2 screenMax = Camera.main.WorldToScreenPoint(worldMax);
        
        bool isInHoleArea = dropPosition.x >= screenMin.x && dropPosition.x <= screenMax.x && dropPosition.y >= screenMin.y && dropPosition.y <= screenMax.y;
        
        if (!isInHoleArea) return false;

        int cubeIndex = _towerStack.IndexOf(cube);
        if (cubeIndex == -1) return false;
        
        _towerStack.RemoveAt(cubeIndex);
        
        cube.DOScale(0, 0.3f).SetEase(Ease.InBack)
            .OnComplete(() => Destroy(cube.gameObject));
        
        for (int i = 0; i < _towerStack.Count; i++)
        {
            var cubeToMove = _towerStack[i];
            float newY = -towerArea.rect.height * 0.5f + cubeToMove.rect.height * 0.5f + (i * cubeToMove.rect.height);
            Vector2 newPos = new Vector2(cubeToMove.anchoredPosition.x, newY);
            cubeToMove.DOAnchorPos(newPos, placeDuration).SetEase(Ease.OutQuad);
        }
        
        if (_uiManager != null) _uiManager.ShowMessage("CUBE_REMOVED");
        if (_saveManager != null) _saveManager.SaveTowerState(_towerStack);
        
        return true;
    }

    public void RemoveCubeFromStack(RectTransform cube)
    {
        if (_towerStack.Contains(cube))
            _towerStack.Remove(cube);
    }



    public void PlaceCube(RectTransform originalCube, Vector2 dropPosition, bool value)
    {
        if (originalCube == null) return;
        RectTransform cube = null;

        if (!value)
        {
            GameObject cubeObject = Instantiate(originalCube.gameObject, this.transform);
            cubeObject.GetComponent<DragHandler>().Initialize(this, true);
             cube = cubeObject.GetComponent<RectTransform>();

            cube.GetComponent<RectTransform>().localScale = Vector3.one;
            cube.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            cube.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
            cube.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 0.5f);
            cube.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.5f);
        }
        else
        {
             cube = originalCube.GetComponent<RectTransform>();
            cube.SetParent(transform);
        }


            Vector3[] corners = new Vector3[4];
        towerArea.GetWorldCorners(corners);

        Vector3 worldMin = corners[0];
        Vector3 worldMax = corners[2];

        Vector2 screenMin = Camera.main.WorldToScreenPoint(worldMin);
        Vector2 screenMax = Camera.main.WorldToScreenPoint(worldMax);

        bool isInTowerArea = dropPosition.x >= screenMin.x && dropPosition.x <= screenMax.x && dropPosition.y >= screenMin.y && dropPosition.y <= screenMax.y;

        if (!isInTowerArea)
        {
            if (_uiManager != null) _uiManager.ShowMessage("MISS");
            Sequence explodeSequence = DOTween.Sequence();
            explodeSequence.Append(cube.DOScale(Vector3.one * 1.3f, 0.15f).SetEase(Ease.OutQuad))
                          .Append(cube.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack))
                          .OnComplete(() => Destroy(cube.gameObject));
            return;
        }

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(dropPosition.x, dropPosition.y, Camera.main.nearClipPlane));
        Vector2 localPos = towerArea.InverseTransformPoint(worldPos);

        float minX = -towerArea.rect.width * 0.5f;
        float maxX = towerArea.rect.width * 0.5f;
        float minY = -towerArea.rect.height * 0.5f;
        float maxY = towerArea.rect.height * 0.5f;

        float clampMinX = minX + cube.rect.width * 0.5f;
        float clampMaxX = maxX - cube.rect.width * 0.5f;
        float clampMinY = minY + cube.rect.height * 0.5f;
        float clampMaxY = maxY - cube.rect.height * 0.5f;

        localPos.x = Mathf.Clamp(localPos.x, clampMinX, clampMaxX);
        localPos.y = Mathf.Clamp(localPos.y, clampMinY, clampMaxY);

        cube.anchoredPosition = localPos;

        if (_towerStack.Count == 0)
        {
            float targetY = clampMinY;
            Vector2 targetPos = new Vector2(localPos.x, targetY);

            cube.DOAnchorPos(targetPos, placeDuration).SetEase(Ease.OutBounce)
                .OnComplete(() =>
                {
                    _towerStack.Add(cube);
                    if (_uiManager != null) _uiManager.ShowMessage("CUBE_PLACED");
                    if (_saveManager != null) _saveManager.SaveTowerState(_towerStack);
                });
            return;
        }

        RectTransform topCube = _towerStack[^1];
        float deltaX = Mathf.Abs(cube.anchoredPosition.x - topCube.anchoredPosition.x);
        float hitThresholdX = cube.rect.width * 0.8f;

        if (deltaX <= hitThresholdX)
        {
            float maxOffset = cube.rect.width * 0.5f;
            float randomOffset = Random.Range(-maxOffset, maxOffset);
            float targetY = topCube.anchoredPosition.y + topCube.rect.height;
            Vector2 targetPos = new Vector2(topCube.anchoredPosition.x + randomOffset, targetY);

            if (targetPos.y > clampMaxY)
            {
                if (_uiManager != null) _uiManager.ShowMessage("MAX_HEIGHT");
                cube.DOScale(0, 0.3f).SetEase(Ease.InBack)
                    .OnComplete(() => Destroy(cube.gameObject));
                return;
            }

            Vector2 bouncePos = targetPos + Vector2.up * 30f;

            cube.DOAnchorPos(bouncePos, placeDuration * 0.3f).SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    cube.DOAnchorPos(targetPos, placeDuration * 0.7f).SetEase(Ease.OutBounce)
                        .OnComplete(() =>
                        {
                            _towerStack.Add(cube);
                            if (_uiManager != null) _uiManager.ShowMessage("CUBE_PLACED");
                            if (_saveManager != null) _saveManager.SaveTowerState(_towerStack);
                        });
                });
        }
        else
        {
            if (_uiManager != null) _uiManager.ShowMessage("MISS");
            Sequence explodeSequence = DOTween.Sequence();
            explodeSequence.Append(cube.DOScale(Vector3.one * 1.3f, 0.15f).SetEase(Ease.OutQuad))
                          .Append(cube.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack))
                          .OnComplete(() => Destroy(cube.gameObject));
        }
    }


    public bool CanAddCube(RectTransform cube)
    {
        if (_towerStack.Count == 0) return true;
        
        float screenHeight = Screen.height;
        float maxY = (screenHeight / 2) - (cube.rect.height / 2);
        
        RectTransform topCube = _towerStack[^1];
        Vector2 nextPos = topCube.anchoredPosition + new Vector2(0, topCube.rect.height);
        
        return nextPos.y <= maxY;
    }

    public float GetTowerHeight()
    {
        if (_towerStack.Count == 0) return 0f;
        
        float totalHeight = 0f;
        foreach (var cube in _towerStack)
        {
            totalHeight += cube.rect.height;
        }
        return totalHeight;
    }

    public int GetTowerCount()
    {
        return _towerStack.Count;
    }

    public void ClearTower()
    {
        if (_towerStack.Count == 0) return;
        
        for (int i = _towerStack.Count - 1; i >= 0; i--)
        {
            var cube = _towerStack[i];
            float delay = (_towerStack.Count - 1 - i) * 0.1f;
            
            cube.DOScale(0, 0.3f).SetDelay(delay).SetEase(Ease.InBack)
                .OnComplete(() => Destroy(cube.gameObject));
        }
        
        _towerStack.Clear();
        if (_saveManager != null) _saveManager.SaveTowerState(_towerStack);
    }

    public bool IsPositionInTowerZone(Vector2 position)
    {
        if (_towerStack.Count == 0) return true;
        
        RectTransform topCube = _towerStack[^1];
        float hitDistance = Vector2.Distance(position, topCube.anchoredPosition);
        float hitThreshold = topCube.rect.width * 0.8f;
        
        return hitDistance <= hitThreshold;
    }

}
