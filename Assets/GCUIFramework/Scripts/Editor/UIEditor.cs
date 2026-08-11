#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

namespace GCUIFramework
{
    public class UIEditor
    {
        private static bool IsInitialize = false;

        /// <summary>
        /// 创建预设好的 面板结构
        /// </summary>
        [MenuItem("GameObject/GCUI/创建UI面板", false, 0)]
        private static void CreateUIPanel()
        {
            if (!IsInitialize) InitializeUIModule();
            GameObject panel = new GameObject("NewPanel");
            Canvas canvas = panel.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = panel.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            panel.AddComponent<GraphicRaycaster>();
            
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;
            
            GameObject mask = new GameObject("Mask");
            mask.transform.SetParent(panel.transform);
            RectTransform maskRect = mask.AddComponent<RectTransform>();
            maskRect.anchorMin = Vector2.zero;
            maskRect.anchorMax = Vector2.one;
            maskRect.sizeDelta = Vector2.zero;
            maskRect.localPosition = Vector3.zero;
            
            CanvasGroup maskCG = mask.AddComponent<CanvasGroup>();
            maskCG.alpha = 0.5f;
            maskCG.blocksRaycasts = true;
            maskCG.interactable = true;
            
            Image maskImage = mask.AddComponent<Image>();
            maskImage.color = new Color(0, 0, 0, 0.5f);
            maskImage.raycastTarget = true;
            
            GameObject content = new GameObject("Content");
            content.transform.SetParent(panel.transform);
            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.1f, 0.1f);
            contentRect.anchorMax = new Vector2(0.9f, 0.9f);
            contentRect.sizeDelta = Vector2.zero;
            contentRect.localPosition = Vector3.zero;
            
            CanvasGroup contentCG = content.AddComponent<CanvasGroup>();
            contentCG.alpha = 1f;
            contentCG.blocksRaycasts = true;
            contentCG.interactable = true;
            
            Selection.activeGameObject = panel;
            Undo.RegisterCreatedObjectUndo(panel, "Create UIPanel");
        }

        /// <summary>
        /// 初始化UI结构面板
        /// </summary>
        [MenuItem("GameObject/GCUI/初始化UI模块", false, 0)]
        private static void Init()
        {
            InitializeUIModule();
        }

        /// <summary>
        /// 初始化UI结构业务逻辑
        /// </summary> 
        private static void InitializeUIModule()
        {
            GameObject uiRoot = GameObject.Find("UIRoot");
            if (uiRoot == null)
            {
                uiRoot = new GameObject("UIRoot");
                Undo.RegisterCreatedObjectUndo(uiRoot, "Create UIRoot");
                Debug.Log("[GCUI]: 创建 UIRoot 成功！");
            }
            else
            {
                Debug.Log("[GCUI]: UIRoot 已存在！");
            }

            Camera uiCamera = GameObject.Find("UICamera")?.GetComponent<Camera>();
            if (uiCamera == null)
            {
                GameObject uiCameraObj = new GameObject("UICamera");
                Undo.RegisterCreatedObjectUndo(uiCameraObj, "Create UICamera");
                uiCamera = uiCameraObj.AddComponent<Camera>();
                Debug.Log("[GCUI]: 创建 UICamera 成功！");
            }
            else
            {
                Debug.Log("[GCUI]: UICamera 已存在！");
            }

            ConfigureUICamera(uiCamera);
            AddUICameraToMainCameraStack(uiCamera);
            CreateUILayers();

            Debug.Log("[GCUI]: UI 模块初始化完成！");
            IsInitialize = true;
        }

        /// <summary>
        /// 配置UI摄像机
        /// </summary>
        /// <param name="uiCamera"></param> 
        private static void ConfigureUICamera(Camera uiCamera)
        {
            if (uiCamera == null) return;
            var urp_data = uiCamera.GetUniversalAdditionalCameraData();
            urp_data.renderType = CameraRenderType.Overlay;
            uiCamera.clearFlags = CameraClearFlags.Depth;
            uiCamera.orthographic = true;
            uiCamera.depth = 10;
            uiCamera.cullingMask = 1 << LayerMask.NameToLayer("UI");
            uiCamera.backgroundColor = new Color(0, 0, 0, 0);
            Debug.Log("[GCUI]: UICamera 配置完成！");
        }

        /// <summary>
        /// 将UI摄像机添加到主摄像机的栈下
        /// </summary>
        /// <param name="uiCamera"></param>
        private static void AddUICameraToMainCameraStack(Camera uiCamera)
        {
            if (uiCamera == null) return;

            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogWarning("[GCUI]: 场景中没有找到摄像机！请手动将 UICamera 添加到主摄像机堆栈。");
                return;
            }
            mainCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("UI"));
            var main_urp_data = mainCamera.GetUniversalAdditionalCameraData();
            main_urp_data.cameraStack.Add(uiCamera);
            Debug.Log("[GCUI]: 已将UICamera添加至栈中");
        }

        /// <summary>
        /// 设置UI摄像机的渲染层级
        /// </summary> 
        private static void CreateUILayers()
        {
            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer == -1)
            {
                Debug.LogWarning("[GCUI]: 场景中没有 UI 层！请手动添加。");
                Debug.LogWarning("[GCUI]: 在 Project Settings -> Tags and Layers 中添加 UI 层。");
            }
        }

        /// <summary>
        /// 生成UI业务逻辑脚本的具体UI创建
        /// </summary>
        [MenuItem("GameObject/GCUI/生成UI业务脚本", false, 1)]
        private static void GenerateScriptFromCanvas()
        {
            GameObject selected = Selection.activeGameObject;
            
            if (selected == null)
            {
                EditorUtility.DisplayDialog("GCUI: 提示", "请先选中一个 GameObject！", "确定");
                return;
            }

            if (selected.GetComponent<Canvas>() == null)
            {
                EditorUtility.DisplayDialog("GCUI: 提示", "选中的 GameObject 没有 Canvas 组件！", "确定");
                return;
            }
            ScriptGenerateWindow.ShowWindow(selected.name);
        }

        /// <summary>
        /// 生成UI 业务脚本的条件设置
        /// </summary>
        /// <returns></returns> 
        [MenuItem("GameObject/GCUI/生成UI业务脚本", true)]
        private static bool ValidateGenerateScript()
        {
            return Selection.activeGameObject != null;
        }

        /// <summary>
        /// 生成UI组件脚本
        /// </summary>
        [MenuItem("GameObject/GCUI/生成UI组件脚本", false, 1)]
        private static void GenerateComponentData()
        {
            GameObject selected = Selection.activeGameObject;
            
            if (selected == null)
            {
                EditorUtility.DisplayDialog("提示", "请先选中一个 GameObject！", "确定");
                return;
            }

            // 检查是否有 Canvas 组件
            if (selected.GetComponent<Canvas>() == null)
            {
                EditorUtility.DisplayDialog("提示", "选中的 GameObject 没有 Canvas 组件！\n请选中带有 Canvas 组件的 GameObject。", "确定");
                return;
            }

            Transform content = selected.transform.Find("Content");
            if (content == null)
            {
                EditorUtility.DisplayDialog("提示", "选中的 GameObject 没有 Content 子物体！\n请确保面板结构正确。", "确定");
                return;
            }
            ComponentDataGenerate.ShowWindow(selected);
        }

        /// <summary>
        /// 生成UI组件脚本的前置条件
        /// </summary>
        /// <returns></returns>
        [MenuItem("GameObject/GCUI/生成UI组件脚本", true)]
        private static bool ValidateGenerateComponentData()
        {
            return Selection.activeGameObject != null;
        }
    }
}
#endif