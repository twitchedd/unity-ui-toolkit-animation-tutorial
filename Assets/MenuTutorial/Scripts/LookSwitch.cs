using UnityEngine;
using UnityEngine.UIElements;

// Filming helper for the closing section. Put it next to the UIDocument.
// It swaps the stylesheet before MainMenu runs. MainMenu.cs and MainMenu.uxml stay as they are.
[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(UIDocument))]
public class LookSwitch : MonoBehaviour
{
    [SerializeField] StyleSheet from;   // MainMenu.uss
    [SerializeField] StyleSheet to;     // Space.uss or Airship.uss

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        Swap(root);
        root.Query().ForEach(Swap);
    }

    void Swap(VisualElement element)
    {
        if (!element.styleSheets.Contains(from)) return;
        element.styleSheets.Remove(from);
        element.styleSheets.Add(to);
    }
}
