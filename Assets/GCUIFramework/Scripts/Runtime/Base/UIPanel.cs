using System;
using UnityEngine;

namespace GCUIFramework
{
    public abstract class UIPanel
    {
        #region 字段声明
        /// <summary>
        /// 面板名称
        /// </summary>
        /// <value></value>
        public string Name { get; set; }
        
        /// <summary>
        /// 是否设置为激活状态
        /// </summary>
        /// <value></value>
        public bool IsVisable { get; set; }

        /// <summary>
        /// 面板Canvas
        /// </summary>
        /// <value></value>
        public Canvas Canvas { get; set; }
        
        /// <summary>
        /// 管理内容的Canvas
        /// </summary>
        /// <value></value>
        public CanvasGroup ContentCanvas { get; set; }
        
        /// <summary>
        /// 遮罩，用于实现遮罩的效果
        /// </summary> 
        /// <value></value>
        public CanvasGroup Mask { get; set; }

        /// <summary>
        /// 当前面板所对应的Transform
        /// </summary> 
        /// <value></value>
        public Transform transform { get; set; }
        
        /// <summary>
        /// 当前面板的UI组建的内容
        /// </summary>
        /// <value></value>
        public Transform Content { get; set; }
        
        /// <summary>
        /// 当前面板所对应的gameObject组件
        /// </summary>
        /// <value></value>
        public GameObject gameObject { get; set; }

        /// <summary>
        /// 是否启用遮罩
        /// </summary> 
        /// <value></value>
        public bool EnableMask { get; set; }

        /// <summary>
        /// 播放动画回调
        /// </summary> 
        public Action<bool> ShowAnimComplete;

        #endregion

        #region 工具类
        /// <summary>
        /// 初始化面板内容
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="transform"></param>
        public void Initialize(string Name, Transform transform)
        {
            this.transform = transform;
            Canvas = transform.GetComponent<Canvas>();
            gameObject = transform.gameObject;
            this.Name = Name;
            Mask = transform.Find("Mask").GetComponent<CanvasGroup>();
            Content = transform.Find("Content").transform;
            ContentCanvas = transform.Find("Content").GetComponent<CanvasGroup>();
            ShowAnimComplete += GameObjectSetVisable;
        }

        /// <summary>
        /// 设置当前的面板为true
        /// </summary>
        /// <param name="isVisable"></param>
        public void SetVisable(bool isVisable)
        {
            Mask.gameObject.SetVisable(EnableMask);
            IsVisable = isVisable;
            ShowAnim(isVisable);
            if (isVisable) OnShow();
            else OnHide();
        }
        #endregion

        #region 生命周期方法
        /// <summary>
        /// 创建时调用好
        /// </summary>
        public virtual void OnCreate() {}

        /// <summary>
        /// 当组件开始时调用
        /// </summary>
        public virtual void OnStart() {}

        /// <summary>
        /// 当窗口隐藏时调用
        /// </summary>
        public virtual void OnShow() {}
        
        /// <summary>
        /// 不断更新时调用
        /// </summary>
        public virtual void OnUpdate() {}

        /// <summary>
        /// 销毁时调用
        /// </summary>
        public virtual void OnDestory()
        {
            ShowAnimComplete -= GameObjectSetVisable;
        }
        
        /// <summary>
        /// 隐藏窗口时调用
        /// </summary>
        public virtual void OnHide() {}

        /// <summary>
        /// 动画播放 如要重写动画逻辑请当动画播放完成后调用回调，并删除base.ShowAnim()
        /// </summary>
        /// <param name="visable"></param> 
        public virtual void ShowAnim(bool visable)
        {
            ShowAnimComplete?.Invoke(visable);
        }
        #endregion

        #region 内部方法
        private void GameObjectSetVisable(bool visable) => gameObject.SetActive(visable);

        #endregion
    }
}


