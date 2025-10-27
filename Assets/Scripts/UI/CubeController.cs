using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CubeController : MonoBehaviour
    {
        private Image _image;

        private void Awake()
        {
            _image = GetComponent<Image>();
        }

        public void SetSprite(Sprite sprite)
        {
            if (_image != null && sprite != null)
            {
                _image.sprite = sprite;
                _image.preserveAspect = true;
            }
        }
    }
}
