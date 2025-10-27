using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class SaveManager
    {
        [System.Serializable]
        private class CubeSaveData
        {
            public string spriteName;
            public SerializableVector2 position;
        }

        [System.Serializable]
        private class TowerSaveData
        {
            public List<CubeSaveData> cubes;
        }

        public void SaveTowerState(List<RectTransform> cubes)
        {
            var data = new TowerSaveData { cubes = new List<CubeSaveData>() };
            foreach (var cube in cubes)
            {
                var img = cube.GetComponent<UnityEngine.UI.Image>();
                data.cubes.Add(new CubeSaveData
                {
                    spriteName = img.sprite != null ? img.sprite.name : "",
                    position = new SerializableVector2(cube.anchoredPosition)
                });
            }
            SerializationManager.Save(data);
        }

        public List<(Sprite sprite, Vector2 position)> LoadTowerState(GameConfig config)
        {
            var loaded = SerializationManager.Load();
            if (loaded is not TowerSaveData data) return null;

            var result = new List<(Sprite, Vector2)>();
            foreach (var cube in data.cubes)
            {
                var sprite = config.cubeSprites.Find(s => s.name == cube.spriteName);
                if (sprite != null)
                    result.Add((sprite, cube.position.ToVector2()));
            }
            return result;
        }

    }


    [System.Serializable]
    public struct SerializableVector2
    {
        public float x;
        public float y;

        public SerializableVector2(Vector2 v)
        {
            x = v.x;
            y = v.y;
        }

        public Vector2 ToVector2() => new Vector2(x, y);
    }

}
