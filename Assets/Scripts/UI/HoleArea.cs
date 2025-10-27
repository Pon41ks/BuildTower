using UnityEngine;
using DG.Tweening;

public class HoleArea : MonoBehaviour
{
    [SerializeField] private RectTransform hole;

    public bool IsInside(Vector2 screenPos)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(hole, screenPos, null, out local);
        float a = hole.rect.width / 2f;
        float b = hole.rect.height / 2f;
        float x = local.x;
        float y = local.y;
        return (x * x) / (a * a) + (y * y) / (b * b) <= 1;
    }

    public void SuckIn(RectTransform cube)
    {
        Vector3 target = hole.TransformPoint(hole.rect.center);
        cube.DOMove(target, 0.4f).SetEase(Ease.InOutQuad)
            .OnComplete(() => cube.DOScale(0, 0.3f).OnComplete(() => Destroy(cube.gameObject)));
    }
}
