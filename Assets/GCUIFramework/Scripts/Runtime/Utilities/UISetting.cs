using UnityEngine;
using UnityEngine.UI;

namespace GCUIFramework
{
    /// <summary>
    /// UI 扩展方法
    /// </summary> 
    public static class UISetting
    {
        public static void SetVisable(this GameObject gameObject, bool visable)
        {
            gameObject.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this Transform transform, bool visable)
        {
            transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this Button button, bool visable)
        {
            button.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this Toggle toggle, bool visable)
        {
            toggle.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this Slider slider, bool visable)
        {
            slider.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this Text text, bool visable)
        {
            text.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this Image image, bool visable)
        {
            image.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this RawImage rawImage, bool visable)
        {
            rawImage.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this InputField inputField, bool visable)
        {
            inputField.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }

        public static void SetVisable(this ScrollRect scrollRect, bool visable)
        {
            scrollRect.transform.localScale = visable ? Vector3.one : Vector2.zero;
        }
    }   
}
