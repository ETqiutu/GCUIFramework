/*
Title: GCUIFramework 一款的高性能UI框架
Author: GameCrafter 游戏工匠
Date: 2026/7/26
Description: UIPanel UI 窗口的基类用于处理所有的基本逻辑
*/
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
            gameObject = transform.gameObject;
            this.Name = Name;
            Mask = transform.Find("Mask").GetComponent<CanvasGroup>();
            Content = transform.Find("Content").transform;
            ContentCanvas = transform.Find("Content").GetComponent<CanvasGroup>();
        }

        /// <summary>
        /// 设置当前的面板为true
        /// </summary>
        /// <param name="isVisable"></param>
        public void SetVisable(bool isVisable)
        {
            IsVisable = isVisable;
            gameObject.SetVisable(isVisable);
            OnHide();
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
        public virtual void OnDestory() {}
        
        /// <summary>
        /// 隐藏窗口时调用
        /// </summary>
        public virtual void OnHide() {}
        #endregion
    }
}


