using UnityEditor;
using UnityEngine;
using System.IO;

namespace GCUIFramework
{
    public class ScriptGenerateWindow : EditorWindow
    {
        private string namespaceName = "Game.UI";
        private string savePath = "Assets/Scripts/UI/";
        private string panelName = "";

        public static void ShowWindow(string panelName)
        {
            ScriptGenerateWindow window = GetWindow<ScriptGenerateWindow>(true, "生成 UIPanel 脚本");
            window.minSize = new Vector2(400, 150);
            window.maxSize = new Vector2(400, 150);
            window.panelName = panelName;
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField($"正在为: {panelName} 生成脚本", EditorStyles.boldLabel);
            
            GUILayout.Space(10);
            namespaceName = EditorGUILayout.TextField("命名空间:", namespaceName);
            savePath = EditorGUILayout.TextField("保存路径:", savePath);
            
            GUILayout.Space(15);
            if (GUILayout.Button("生成脚本", GUILayout.Height(30)))
            {
                Generate();
            }
        }

        private void Generate()
        {
            if (string.IsNullOrEmpty(panelName))
            {
                Debug.LogError("[GCUI]: 面板名称不能为空！");
                return;
            }

            bool success = FileBuilder.GenerateUIScript(panelName, savePath, namespaceName);
            
            if (success)
            {
                string filePath = Path.Combine(savePath, $"{panelName}.cs");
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
}