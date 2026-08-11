using UnityEngine;
using GCUIFramework;
using Game.UI;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    
    void Start()
    {
        UIManager.Instance.LoadPanel<RegisterPanel>(LoadType.Resources);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.S].wasPressedThisFrame)
        {
            UIManager.Instance.DisablePanel<RegisterPanel>();
        }
    }
}
