using UnityEditor;
using UnityEngine;
using System.IO;

namespace GCUIFramework
{
    public class ComponentDataGenerate : EditorWindow
    {
        /// <summary>
        /// 默认命名空间
        /// </summary>
        private string namespaceName = "Game.UI";

        /// <summary>
        /// 文件保存路径
        /// </summary> 
        private string savePath = "Assets/Scripts/UI/";
        
        /// <summary>
        /// 面板名称
        /// </summary> 
        private string panelName = "";

        /// <summary>
        /// 构建目标GameObject
        /// </summary> 
        private GameObject targetPanel;

        /// <summary>
        /// 展示窗口
        /// </summary>
        /// <param name="panel"></param>
        public static void ShowWindow(GameObject panel)
        {
            ComponentDataGenerate window = GetWindow<ComponentDataGenerate>(true, "生成组件脚本");
            window.minSize = new Vector2(400, 180);
            window.maxSize = new Vector2(400, 180);
            window.targetPanel = panel;
            window.panelName = panel.name;
            window.Show();
        }

        /// <summary>
        /// GUI 渲染
        /// </summary> 
        private void OnGUI()
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField($"{panelName} 生成组件脚本", EditorStyles.boldLabel);
            
            GUILayout.Space(10);
            namespaceName = EditorGUILayout.TextField("命名空间:", namespaceName);
            savePath = EditorGUILayout.TextField("保存路径:", savePath);
            
            GUILayout.Space(15);
            if (GUILayout.Button("生成脚本", GUILayout.Height(30)))
            {
                Generate();
            }
        }

        /// <summary>
        /// 生成内容
        /// </summary> 
        private void Generate()
        {
            if (string.IsNullOrEmpty(panelName))
            {
                Debug.LogError("[GCUI]: 面板名称不能为空！");
                return;
            }

            if (targetPanel == null)
            {
                Debug.LogError("[GCUI]: 目标面板为空！");
                return;
            }

            string components = FileBuilder.BuildComponent(targetPanel);
            if (string.IsNullOrEmpty(components))
            {
                Debug.LogError("[GCUI]: 生成组件代码失败！");
                return;
            }

            TextAsset template = FileBuilder.CompomentData;
            if (template == null)
            {
                Debug.LogError("[GCUI]: 找不到 ComponentData.txt 模板文件！");
                return;
            }

            string scriptContent = template.text;
            scriptContent = scriptContent.Replace("{CLASSNAME}", panelName);
            scriptContent = scriptContent.Replace("{NAMESPACE}", namespaceName);
            scriptContent = scriptContent.Replace("{CONTENT}", components);
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
                AssetDatabase.Refresh();
            }

            string filePath = Path.Combine(savePath, $"{panelName}CompoentData.cs");
            File.WriteAllText(filePath, scriptContent);
            AssetDatabase.Refresh();
            
            Debug.Log($"[GCUI]: 脚本生成成功！路径: {filePath}");
            var obj = AssetDatabase.LoadAssetAtPath<MonoScript>(filePath);
            if (obj != null)
            {
                Selection.activeObject = obj;
                EditorGUIUtility.PingObject(obj);
            }
            
            this.Close();
        }
    }
}