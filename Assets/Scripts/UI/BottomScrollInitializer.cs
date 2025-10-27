using UnityEngine;
using Core;
using UI;
using Zenject;

namespace UI
{
    public class BottomScrollInitializer : MonoBehaviour
    {
        [SerializeField] private GameObject cubePrefab;
        [SerializeField] private Transform content;

        private TowerManager _towerManager;
        private UIManager _uiManager;
        private GameConfig _config;

        [Inject]
        public void Construct(TowerManager towerManager, UIManager uiManager, GameConfig config)
        {
            _towerManager = towerManager;
            _uiManager = uiManager;
            _config = config;
        }

        private void Start()
        {
            PopulateScroll();
        }

        private void PopulateScroll()
        {
            for (int i = 0; i < _config.cubeCount; i++)
            {
                var cube = Instantiate(cubePrefab, content);
                cube.GetComponent<RectTransform>().localScale = Vector3.one;
                cube.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                cube.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
                cube.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 0.5f);
                cube.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.5f);

                var controller = cube.GetComponent<CubeController>();
                if (_config.cubeSprites.Count > 0)
                    controller.SetSprite(_config.cubeSprites[i]);

                var drag = cube.GetComponent<DragHandler>();
                drag.Initialize(_towerManager, false);
            }
        }
    }
}
