using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the seed packets as big colored buttons and sends the player's choice to the puzzle.</summary>
public class SeedPickerView : MonoBehaviour
{
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button packetTemplate;
    [SerializeField] private Button hintButton;
    [SerializeField] private Color hintOutline = new Color(0.13f, 0.3f, 0.17f, 1f);
    [SerializeField] private Vector2 hintOutlineSize = new Vector2(10f, 10f);
    [SerializeField, Min(1f)] private float hintScale = 1.12f;

    private readonly List<Button> packets = new List<Button>();

    private void OnEnable()
    {
        puzzle.PuzzleAvailable += Show;
        puzzle.HintChanged += ShowHint;
        puzzle.Solved += Hide;
        hintButton.onClick.AddListener(puzzle.RequestHint);
        panel.SetActive(false);
    }

    private void OnDisable()
    {
        puzzle.PuzzleAvailable -= Show;
        puzzle.HintChanged -= ShowHint;
        puzzle.Solved -= Hide;
        hintButton.onClick.RemoveListener(puzzle.RequestHint);
    }

    private void Show()
    {
        foreach (Button old in packets) Destroy(old.gameObject);
        packets.Clear();

        IReadOnlyList<SeedKind> options = puzzle.Choices.Options;
        for (int i = 0; i < options.Count; i++)
        {
            int index = i;
            Button packet = Instantiate(packetTemplate, packetTemplate.transform.parent);
            packet.gameObject.SetActive(true);
            packet.GetComponent<Image>().color = options[i].color;
            packet.GetComponentInChildren<HebrewLabel>().Set(options[i].hebrewName);
            packet.onClick.AddListener(() => puzzle.Choose(index));
            packets.Add(packet);
        }

        panel.SetActive(true);
        hintButton.gameObject.SetActive(puzzle.Level.hint == HintMode.OnRequest && !puzzle.HintVisible);
        ShowHint();
    }

    private void ShowHint()
    {
        if (!puzzle.HintVisible || packets.Count == 0) return;
        hintButton.gameObject.SetActive(false);

        Button correct = packets[puzzle.Choices.CorrectIndex];
        var outline = correct.GetComponent<Outline>();
        if (outline == null) outline = correct.gameObject.AddComponent<Outline>();
        outline.effectColor = hintOutline;
        outline.effectDistance = hintOutlineSize;
        correct.transform.localScale = Vector3.one * hintScale;
    }

    private void Hide(SeedKind seed) => panel.SetActive(false);
}
