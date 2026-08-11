using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Text;

namespace GCUIFramework
{
    public static class FileBuilder
    {
        /// <summary>
        /// 返回业务脚本模板
        /// </summary> 
        public static TextAsset UITemplate
        {
            get
            {
                return AssetDatabase.LoadAssetAtPath<TextAsset>(
                    "Assets/GCUIFramework/Data/UITemplate.txt"
                );
            }
        }

        /// <summary>
        /// 返回组件脚本模板
        /// </summary>
        public static TextAsset CompomentData
        {
            get
            {
                return AssetDatabase.LoadAssetAtPath<TextAsset>(
                    "Assets/GCUIFramework/Data/ComponentData.txt"
                );
            }
        }

        /// <summary>
        /// 构建业务逻辑脚本内容
        /// </summary>
        /// <param name="panelName"></param>
        /// <param name="namespaceName"></param>
        /// <returns></returns> 
        public static string BuildContent(string panelName, string namespaceName = "Game.UI")
        {
            if (UITemplate == null)
            {
                Debug.LogError("[GCUI]: 找不到模板文件！请确保 UITemplate.txt 存在于 Assets/GCUIFramework/Data/ 目录下");
                return null;
            }

            string template = UITemplate.text;
            template = template.Replace("{CLASSNAME}", panelName);
            template = template.Replace("{NAMESPACE}", namespaceName);
            
            return template;
        }

        /// <summary>
        /// 生成UI业务脚本
        /// </summary>
        /// <param name="panelName"></param>
        /// <param name="savePath"></param>
        /// <param name="namespaceName"></param>
        /// <returns></returns> 
        /// <returns></returns>
        public static bool GenerateUIScript(string panelName, string savePath = "Assets/Scripts/UI/", string namespaceName = "GCUIFramework")
        {
            if (string.IsNullOrEmpty(panelName))
            {
                Debug.LogError("[GCUI]: 面板名称不能为空！");
                return false;
            }
            string content = BuildContent(panelName, namespaceName);
            if (string.IsNullOrEmpty(content))
            {
                return false;
            }

            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
                AssetDatabase.Refresh();
            }
            string filePath = Path.Combine(savePath, $"{panelName}.cs");
            File.WriteAllText(filePath, content);
            AssetDatabase.Refresh();
            Debug.Log($"[GCUI]: 脚本生成成功！路径: {filePath}");
            return true;
        }
        
        /// <summary>
        /// 构建UI组件脚本
        /// </summary>
        /// <param name="panel"></param>
        /// <returns></returns> 
        public static string BuildComponent(GameObject panel)
        {
            if (panel == null)
            {
                Debug.LogError("[GCUI]: Panel 为空！");
                return string.Empty;
            }

            Transform content = panel.transform.Find("Content");
            if (content == null)
            {
                Debug.LogError("[GCUI]: 无法生成脚本，找不到 Content！");
                return string.Empty;
            }

            Transform[] allChildren = content.GetComponentsInChildren<Transform>(true);
            StringBuilder stringBuilder = new StringBuilder();
            List<string> fieldList = new List<string>();
            
            foreach (Transform child in allChildren)
            {
                if (child == content) continue;
                
                string childName = child.name;
                if (child.GetComponent<Image>() != null)
                {
                    fieldList.Add($"        private Image {childName}Image;");
                }
                if (child.GetComponent<Button>() != null)
                {
                    fieldList.Add($"        private Button {childName}Button;");
                }
                if (child.GetComponent<Text>() != null)
                {
                    fieldList.Add($"        private Text {childName}Text;");
                }
                if (child.GetComponent<TextMeshProUGUI>() != null)
                {
                    fieldList.Add($"        private TextMeshProUGUI {childName}TextMeshProUGUI;");
                }
                if (child.GetComponent<InputField>() != null)
                {
                    fieldList.Add($"        private InputField {childName}InputField;");
                }
                if (child.GetComponent<Slider>() != null)
                {
                    fieldList.Add($"        private Slider {childName}Slider;");
                }
                if (child.GetComponent<Dropdown>() != null)
                {
                    fieldList.Add($"        private Dropdown {childName}Dropdown;");
                }
                if (child.GetComponent<Toggle>() != null)
                {
                    fieldList.Add($"        private Toggle {childName}Toggle;");
                }
                if (child.GetComponent<ScrollRect>() != null)
                {
                    fieldList.Add($"        private ScrollRect {childName}ScrollRect;");
                }
                if (child.GetComponent<RawImage>() != null)
                {
                    fieldList.Add($"        private RawImage {childName}RawImage;");
                }
            }
            if (fieldList.Count == 0)
            {
                return "        // 没有找到任何 UI 组件\n";
            }
            foreach (string field in fieldList)
            {
                stringBuilder.AppendLine(field);
            }
            
            stringBuilder.AppendLine();
            stringBuilder.AppendLine($"        private void BindComponent()");
            stringBuilder.AppendLine("        {");
            stringBuilder.AppendLine("            Transform content = Content;");
            stringBuilder.AppendLine("            if (content == null) return;");
            
            foreach (Transform child in allChildren)
            {
                if (child == content) continue;
                
                string childName = child.name;
                string path = GetRelativePath(content, child);
                
                if (child.GetComponent<Image>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}Image = content.Find(\"{path}\")?.GetComponent<Image>();");
                }
                if (child.GetComponent<Button>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}Button = content.Find(\"{path}\")?.GetComponent<Button>();");
                }
                if (child.GetComponent<Text>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}Text = content.Find(\"{path}\")?.GetComponent<Text>();");
                }
                if (child.GetComponent<TextMeshProUGUI>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}TextMeshProUGUI = content.Find(\"{path}\")?.GetComponent<TextMeshProUGUI>();");
                }
                if (child.GetComponent<InputField>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}InputField = content.Find(\"{path}\")?.GetComponent<InputField>();");
                }
                if (child.GetComponent<Slider>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}Slider = content.Find(\"{path}\")?.GetComponent<Slider>();");
                }
                if (child.GetComponent<Dropdown>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}Dropdown = content.Find(\"{path}\")?.GetComponent<Dropdown>();");
                }
                if (child.GetComponent<Toggle>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}Toggle = content.Find(\"{path}\")?.GetComponent<Toggle>();");
                }
                if (child.GetComponent<ScrollRect>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}ScrollRect = content.Find(\"{path}\")?.GetComponent<ScrollRect>();");
                }
                if (child.GetComponent<RawImage>() != null)
                {
                    stringBuilder.AppendLine($"            {childName}RawImage = content.Find(\"{path}\")?.GetComponent<RawImage>();");
                }
            }
            
            stringBuilder.AppendLine("        }");
            
            return stringBuilder.ToString();
        }

        /// <summary>
        /// 得到子物体到父物体的真实相对路径
        /// </summary>
        /// <param name="parent">父物体</param>
        /// <param name="child">子物体</param>
        /// <returns></returns>
        private static string GetRelativePath(Transform parent, Transform child)
        {
            if (child == parent) return "";
            
            List<string> pathParts = new List<string>();
            Transform current = child;
            
            while (current != null && current != parent)
            {
                pathParts.Insert(0, current.name);
                current = current.parent;
            }
            
            return string.Join("/", pathParts);
        }
    }
}