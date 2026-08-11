using UnityEngine;
using UnityEngine.UI;
using GCUIFramework;

// 前情提要：如要使用Button等脚本逻辑请首先使用组件生成生成附属文件，最好在统一命名空间下

namespace Game.UI
{
    public partial class RegisterPanel : UIPanel
    {
        #region 生命周期方法
        public override void OnCreate()
        {
            base.OnCreate();
            Debug.Log($"[GCUI]: RegisterPanel 创建完成");
            
            // 在这里查找并绑定UI组件
            // Transform content = Content;
            // btnConfirm = content.Find("BtnConfirm")?.GetComponent<Button>();
            // btnConfirm?.onClick.AddListener(OnConfirmClick);
        }

        public override void OnStart()
        {
            base.OnStart();
            Debug.Log($"[GCUI]: RegisterPanel Start");
        }

        public override void OnShow()
        {
            base.OnShow();
            Debug.Log($"[GCUI]: RegisterPanel 显示");
            // 每次显示时的逻辑
        }

        public override void OnHide()
        {
            base.OnHide();
            Debug.Log($"[GCUI]: RegisterPanel 隐藏");
            // 每次隐藏时的逻辑
        }

        public override void OnDestory()
        {
            base.OnDestory();
            Debug.Log($"[GCUI]: RegisterPanel 销毁");
            
            // 解绑事件
            // btnConfirm?.onClick.RemoveListener(OnConfirmClick);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            // 每帧更新的逻辑（慎用）
        }
        #endregion

        #region 动画系统（可选）
        // 如果需要有动画效果，重写此方法
        // public override void ShowAnim(bool visable)
        // {
        //     if (visable)
        //     {
        //         // 播放显示动画
        //         // 动画完成后调用 ShowAnimComplete?.Invoke(true);
        //         ShowAnimComplete?.Invoke(true);
        //     }
        //     else
        //     {
        //         // 播放隐藏动画
        //         // 动画完成后调用 ShowAnimComplete?.Invoke(false);
        //         ShowAnimComplete?.Invoke(false);
        //     }
        // }
        #endregion

        #region 业务逻辑
        // 在这里写你的业务方法
        
        // private void OnConfirmClick()
        // {
        //     Debug.Log("确认按钮被点击");
        // }
        
        // public void Show()
        // {
        //     Debug.Log("窗口被展示");
        // }
        
        // public void Hide()
        // {
        //     Debug.Log("窗口被隐藏");
        // }
        #endregion
    }
}