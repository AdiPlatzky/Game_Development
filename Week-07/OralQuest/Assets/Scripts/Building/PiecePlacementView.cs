using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The panel where the player chooses where to put the new garden piece. Every place in the garden
/// is one big button (empty places can be chosen, taken places show the name of the piece that
/// stands there). "אחר כך" closes the panel without placing: the piece is kept and offered again.
/// When every piece is already owned, a warm thank-you line is shown instead.
/// </summary>
public class PiecePlacementView : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private HebrewLabel title;
    [SerializeField, Tooltip("A hidden button inside the grid. One copy is made for every place in the garden.")]
    private Button slotTemplate;
    [SerializeField] private Button laterButton;
    [SerializeField, Tooltip("The text of the later / continue button.")]
    private HebrewLabel laterLabel;
    [SerializeField] private Color occupiedColor = new Color(0.7f, 0.62f, 0.5f);
    [SerializeField, Min(0.1f), Tooltip("How long the panel waits before it appears, so the blooming can be enjoyed.")]
    private float defaultDelaySeconds = 2f;

    [Header("Texts (Hebrew)")]
    [SerializeField, Tooltip("{0} = the name of the new piece.")]
    private string receivedFormat = "קיבלתם: {0}. איפה נניח אותו?";
    [SerializeField, Tooltip("{0} = the number of the place.")]
    private string freeSlotFormat = "מקום {0}";
    [SerializeField] private string laterText = "אחר כך";
    [SerializeField] private string continueText = "המשך";
    [SerializeField] private string thankYouText = "הגינה שלכם שלמה. תודה שדאגתם לה, היא יפה בזכותכם.";

    private readonly List<Button> slotButtons = new List<Button>();
    private Coroutine pending;

    /// <summary>True from the moment a piece is offered until the panel is closed.</summary>
    public bool IsBusy { get; private set; }

    /// <summary>The player chose an empty place (zero based).</summary>
    public event Action<int> SlotChosen;

    /// <summary>The panel was closed, whether a place was chosen or not.</summary>
    public event Action Closed;

    private void OnEnable()
    {
        laterButton.onClick.AddListener(Close);
        panel.SetActive(false);
    }

    private void OnDisable()
    {
        laterButton.onClick.RemoveListener(Close);
        if (pending != null) StopCoroutine(pending);
        pending = null;
        IsBusy = false;
    }

    /// <summary>
    /// Offers a piece. A null piece means everything is owned already: the thank-you line is shown.
    /// "delaySeconds" below zero uses the default delay.
    /// </summary>
    public void Offer(GardenBuild build, GardenPiece piece, IReadOnlyList<GardenPiece> catalog, float delaySeconds = -1f)
    {
        IsBusy = true;
        if (pending != null) StopCoroutine(pending);
        pending = StartCoroutine(ShowAfterDelay(build, piece, catalog, delaySeconds < 0f ? defaultDelaySeconds : delaySeconds));
    }

    private IEnumerator ShowAfterDelay(GardenBuild build, GardenPiece piece, IReadOnlyList<GardenPiece> catalog, float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);
        pending = null;
        Fill(build, piece, catalog);
        panel.SetActive(true);
    }

    private void Fill(GardenBuild build, GardenPiece piece, IReadOnlyList<GardenPiece> catalog)
    {
        foreach (Button old in slotButtons) Destroy(old.gameObject);
        slotButtons.Clear();

        bool anyFree = false;
        for (int slot = 0; slot < build.SlotCount; slot++)
        {
            if (build.PieceAt(slot) == null) anyFree = true;
        }

        if (piece == null || !anyFree)
        {
            title.Set(thankYouText);
            laterLabel.Set(continueText);
            return;
        }

        title.Set(string.Format(receivedFormat, piece.displayName));
        laterLabel.Set(laterText);

        for (int slot = 0; slot < build.SlotCount; slot++)
        {
            int index = slot;
            string occupant = build.PieceAt(slot);
            Button button = Instantiate(slotTemplate, slotTemplate.transform.parent);
            button.gameObject.SetActive(true);
            HebrewLabel label = button.GetComponentInChildren<HebrewLabel>();
            if (occupant == null)
            {
                label.Set(string.Format(freeSlotFormat, slot + 1));
                button.onClick.AddListener(() => Choose(index));
            }
            else
            {
                label.Set(NameOf(occupant, catalog));
                button.interactable = false;
                button.GetComponent<Image>().color = occupiedColor;
            }
            slotButtons.Add(button);
        }
    }

    private static string NameOf(string id, IReadOnlyList<GardenPiece> catalog)
    {
        if (catalog != null)
        {
            foreach (GardenPiece candidate in catalog)
            {
                if (candidate != null && candidate.id == id) return candidate.displayName;
            }
        }
        return id;
    }

    private void Choose(int slot)
    {
        SlotChosen?.Invoke(slot);
        Close();
    }

    private void Close()
    {
        panel.SetActive(false);
        IsBusy = false;
        Closed?.Invoke();
    }
}
