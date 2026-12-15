using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Sets Hebrew text on a uGUI Text, converting it to the order uGUI draws.</summary>
[RequireComponent(typeof(Text))]
public class HebrewLabel : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxCharsPerLine = 26;

    private Text text;

    /// <summary>Raised after new text was set. Lets a card show itself when it has something new to say.</summary>
    public event Action Changed;

    public void Set(string logical)
    {
        if (text == null) text = GetComponent<Text>();
        text.text = HebrewText.Display(logical, maxCharsPerLine);
        Changed?.Invoke();
    }
}
