using System;
using System.Collections.Generic;
using System.IO;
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
        /// 是否为单一遮罩
        /// </summary> 
        public bool IsSingleMask = false;

        /// <summary>
        /// 当前激活状态下的所有面板的列表
        /// </summary>
        /// <typeparam name="UIPanel"></typeparam>
        /// <returns></returns>
        private Dictionary<string, UIPanel> visablePanelDic = new Dictionary<string, UIPanel>();

        /// <summary>
        /// 当前面板下所有的面板的字典
        /// </summary>
        /// <typeparam name="string"></typeparam>
        /// <typeparam name="UIPanel"></typeparam>
        /// <returns></returns>
        private Dictionary<string, UIPanel> panelDic = new Dictionary<string, UIPanel>();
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
        /// <summary>
        /// 打开窗口
        /// </summary>
        /// <typeparam name="T"></typeparam> 
        public T LoadPanel<T>(LoadType Type, string bundleName = "") where T : UIPanel, new()
        {
            string UIName = typeof(T).Name;
            if (panelDic.ContainsKey(UIName) && visablePanelDic.ContainsKey(UIName))
            {
                Debug.Log("[GCUI]: 当前UI界面已经加载!");
                return (T)panelDic[UIName];
            }
            if (panelDic.ContainsKey(UIName) && !visablePanelDic.ContainsKey(UIName))
            {
                ShowPanel<T>();
                return (T)panelDic[UIName];
            }
            T panel = new T();
            GameObject panelObject;
            switch (Type)
            {
                case LoadType.Resources:
                    panelObject = GameObject.Instantiate(LoadPrefabInResources<T>(), uiRoot);
                    break;
                case LoadType.HotPatch:
                    panelObject = GameObject.Instantiate(LoadPrefabInStreamingAssetBundle<T>(bundleName), uiRoot);
                    break;
                case LoadType.Streaming:
                    panelObject = GameObject.Instantiate(LoadPrefabInStreamingAssetBundle<T>(bundleName), uiRoot);
                    break;
                default:
                    panelObject = null;
                    break;
            }
            panel.Initialize(UIName, panelObject.transform);
            panelDic.Add(UIName, panel);
            panel.OnCreate();
            panel.OnStart();
            ShowPanel<T>();
            return (T)panelDic[UIName];
        }

        /// <summary>
        /// 移除面板，删除当前的面板
        /// </summary>
        /// <typeparam name="T"></typeparam> 
        public void DestoryPanel<T>() where T : UIPanel
        {
            string UIName = typeof(T).Name;
            if (!panelDic.ContainsKey(UIName))
            {
                Debug.LogError("[GCUI]: 当前面板不存在！");
                return;
            }
            UIPanel panel = panelDic[UIName];
            if (visablePanelDic.ContainsKey(UIName))
                DisablePanel<T>();
            GameObject.Destroy(panel.gameObject);
            panel.OnDestory();
            Debug.Log("[GCUI]: 面板卸载成功!");
            return;
        }

        /// <summary>
        /// 展示窗口
        /// </summary>
        /// <typeparam name="T"></typeparam> 
        public void ShowPanel<T>() where T : UIPanel
        {
            string UIName = typeof(T).Name;
            if (panelDic.ContainsKey(UIName) && !visablePanelDic.ContainsKey(UIName))
            {
                UIPanel panel = panelDic[UIName];
                panel.SetVisable(true);
                foreach (var visable_panel in visablePanelDic)
                {
                    visable_panel.Value.Canvas.sortingOrder = 0;
                    if (IsSingleMask)
                        visable_panel.Value.Mask.alpha = 0;
                }
                panel.Canvas.sortingOrder = 1;
                panel.Mask.alpha = 0.6f;
                visablePanelDic.Add(UIName, panel);
                Debug.Log("[GCUI]: 面板已经展示!");    
            }
            else
            {
                Debug.LogError("[GCUI]: 当前,面板未加载");
                return;
            }
        }

        /// <summary>
        /// 隐藏面板
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public void DisablePanel<T>() where T : UIPanel
        {
            string UIName = typeof(T).Name;
            if (panelDic.ContainsKey(UIName) && visablePanelDic.ContainsKey(UIName))
            {
                UIPanel panel = visablePanelDic[UIName];
                panel.SetVisable(false);
                visablePanelDic.Remove(UIName);
                Debug.Log("[GCUI]: 面板已经隐藏!");    
            }
            else
            {
                Debug.LogError("[GCUI]: 当前面板未加载或者已经为Disable");
                return;
            }
        }
        #endregion

        #region 预制体加载
        /// <summary>
        /// 使用Unity Resources API加载预制体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns> 
        public GameObject LoadPrefabInResources<T>() where T : UIPanel
        {
            Type type = typeof(T);
            GameObject panel = Resources.Load<GameObject>($"UIPanels/{type.Name}");
            return panel;
        }

        /// <summary>
        /// 使用AssetBundle API加载预制体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bundleName"></param>
        /// <returns></returns> 
        public GameObject LoadPrefabInLocalAssetBundle<T>(string bundleName) where T : UIPanel
        {
            Type type = typeof(T);
            string assetName = type.Name;     
            
            string bundlePath = Path.Combine(Application.persistentDataPath, bundleName);
            
            AssetBundle bundle = null;
            foreach (var loadedBundle in AssetBundle.GetAllLoadedAssetBundles())
            {
                if (loadedBundle.name == bundleName)
                {
                    bundle = loadedBundle;
                    break;
                }
            }
            if (bundle == null)
            {
                bundle = AssetBundle.LoadFromFile(bundlePath);
                if (bundle == null)
                {
                    Debug.LogError($"[GCUI]: 加载AssetBundle失败: {bundlePath}");
                    return null;
                }
            }
            
            GameObject panel = bundle.LoadAsset<GameObject>(assetName);
            if (panel == null)
            {
                Debug.LogError($"[GCUI]: 从Bundle加载预制体失败: {assetName}");
            }
            
            return panel;
        }

        /// <summary>
        /// 使用StraamingAsset的路径并且使用AssetBundle的方式加载UI预制体
        /// </summary>
        /// <param name="bundleName"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public GameObject LoadPrefabInStreamingAssetBundle<T>(string bundleName) where T : UIPanel
        {
            Type type = typeof(T);
            string assetName = type.Name;     
            
            string bundlePath = Path.Combine(Application.streamingAssetsPath, bundleName);
            
            AssetBundle bundle = null;
            foreach (var loadedBundle in AssetBundle.GetAllLoadedAssetBundles())
            {
                if (loadedBundle.name == bundleName)
                {
                    bundle = loadedBundle;
                    break;
                }
            }
            if (bundle == null)
            {
                bundle = AssetBundle.LoadFromFile(bundlePath);
                if (bundle == null)
                {
                    Debug.LogError($"[GCUI]: 加载AssetBundle失败: {bundlePath}");
                    return null;
                }
            }
            
            GameObject panel = bundle.LoadAsset<GameObject>(assetName);
            if (panel == null)
            {
                Debug.LogError($"[GCUI]: 从Bundle加载预制体失败: {assetName}");
            }
            
            return panel;
        }
        #endregion
    }
}
