using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MiniGame/GameConfig")]
public class GameConfig : ScriptableObject
{
    
        [Header("Количество кубиков внизу")]
        public int cubeCount = 20;

        [Header("Список спрайтов кубиков")]
        public List<Sprite> cubeSprites;

        public GameConfig LoadConfig() => this;


}