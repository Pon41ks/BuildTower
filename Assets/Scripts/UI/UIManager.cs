using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float displayDuration = 1.5f;

    private readonly Dictionary<string, string> messages = new()
    {
        { "CUBE_PLACED", "Куб установлен!" },
        { "MISS", "Куб промах!" },
        { "CUBE_IN_HOLE", "Куб в дыре!" },
        { "MAX_HEIGHT", "Достигнут лимит высоты!" },
        { "CUBE_REMOVED", "Куб удален!" }
    };

    private Tween _currentTween;

    public void ShowMessage(string key)
    {
        if (!messages.TryGetValue(key, out var message)) return;

        _currentTween?.Kill();

        messageText.text = message;
        messageText.alpha = 0;

        _currentTween = DOTween.Sequence()
            .Append(messageText.DOFade(1f, fadeDuration))
            .AppendInterval(displayDuration)
            .Append(messageText.DOFade(0f, fadeDuration));
    }
}
