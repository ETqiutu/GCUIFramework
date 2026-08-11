using UnityEngine;
using UnityEngine.UI;
using GCUIFramework;
using TMPro;
// 请确保游戏物体挂载的组件名称不一致才可以正常生成
namespace Game.UI
{
    public partial class RegisterPanel : UIPanel
    {
        #region 生成所有的组件脚本
        private Image BackGroundImage;
        private TextMeshProUGUI TitleTextMeshProUGUI;

        private void BindComponent()
        {
            Transform content = Content;
            if (content == null) return;
            BackGroundImage = content.Find("BackGround")?.GetComponent<Image>();
            TitleTextMeshProUGUI = content.Find("Title")?.GetComponent<TextMeshProUGUI>();
        }

        #endregion
    }
}