/*
Title: GCUIFramework 一款的高性能UI框架
Author: GameCrafter 游戏工匠
Date: 2026/7/26
Description: UIManager UI 窗口管理类，管理所有的UI窗口
*/
using System.Collections.Generic;
using UnityEngine;

namespace GCUIFramework
{
    public class UIManager
    {
        #region 单例模式声明
        private static UIManager instance;

        public static UIManager Instance
        {
            get
            {
                if (instance == null) instance = new UIManager();
                return instance;
            }
        }
        #endregion
        
        #region 所有字段
        /// <summary>
        /// 这个时专门用来渲染UI的摄像机，这个可以很好的管理我们UI的渲染内容
        /// </summary>
        private Camera uiCamera;

        /// <summary>
        /// 这个是我们的UI的根路径，管理我们的面板的父节点
        /// </summary>
        private Transform uiRoot;

        /// <summary>
        /// 状态下的所有的面板
        /// </summary> 
        /// <returns></returns>
        private List<UIPanel> allPanels = new List<UIPanel>();

        /// <summary>
        /// 当前激活状态下的所有面板的列表
        /// </summary>
        /// <typeparam name="UIPanel"></typeparam>
        /// <returns></returns>
        private List<UIPanel> visablePanels = new List<UIPanel>();

        /// <summary>
        /// 当前面板下所有的面板的字典
        /// </summary>
        /// <typeparam name="string"></typeparam>
        /// <typeparam name="UIPanel"></typeparam>
        /// <returns></returns>
        private Dictionary<string, UIPanel> panelDic = new Dictionary<string, UIPanel>();
        
        /// <summary>
        /// 当前面板的队列，适用于我们的UI面板
        /// </summary>
        /// <typeparam name="UIPanel"></typeparam>
        /// <returns></returns>
        private Queue<UIPanel> panelStack = new Queue<UIPanel>();
        #endregion

        #region 初始化方法
        /// <summary>
        /// 取得当前场景下的摄像机以及UI组件的根节点
        /// </summary>
        public void Initialize()
        {
            uiCamera = GameObject.Find("UICamera").GetComponent<Camera>();
            uiRoot = GameObject.Find("UIRoot").transform;
        }
        #endregion

        #region 窗口管理
        
        

        #endregion
    }
}
