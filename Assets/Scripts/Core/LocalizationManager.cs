using System.Collections.Generic;

namespace Core
{
    public class LocalizationManager
    {
        private readonly Dictionary<string, string> _localizedText = new()
        {
            { "PLACE_CUBE", "Кубик установлен" },
            { "MISS_CUBE", "Мимо башни!" },
            { "REMOVE_CUBE", "Кубик удалён" },
            { "MAX_HEIGHT", "Достигнута максимальная высота!" }
        };

        public string Get(string key)
        {
            if (_localizedText.ContainsKey(key))
                return _localizedText[key];
            return key;
        }
    }
}
