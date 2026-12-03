using System;
using UnityEngine;
using UnityEngine.UI;

namespace Garden.Runtime
{
    /// <summary>
    /// The on-screen texts and buttons. All Hebrew strings are fields, so they can be changed in the
    /// Inspector without touching code.
    /// </summary>
    public class GardenHud : MonoBehaviour
    {
        [SerializeField] private Text seedText;
        [SerializeField] private Text hintText;
        [SerializeField] private Text progressText;
        [SerializeField] private Text promptText;
        [SerializeField] private Text messageText;
        [SerializeField] private GameObject messagePanel;
        [SerializeField] private Button newGardenButton;
        [SerializeField] private Text newGardenLabel;
        [SerializeField] private Button doneButton;
        [SerializeField] private Text doneLabel;

        [SerializeField] private string seedFormat = "גינה מספר {0}";
        [SerializeField, TextArea] private string hint =
            "פותחים את הפה לאט, ואחר כך מכווצים שפתיים. כל תנועה מקדמת את הגנן בשביל.\n" +
            "בלי מצלמה: מקש רווח או הכפתור. מצלמה: Q או E. גינה חדשה: R";
        [SerializeField] private string progressFormat = "{0} מתוך {1}";
        [SerializeField, TextArea] private string goalMessage = "הגעתם לערוגה.\nהגינה פורחת";
        [SerializeField] private string newGardenCaption = "גינה חדשה (R)";
        [SerializeField] private string doneCaption = "עשיתי";
        [Tooltip("Hebrew lines are wrapped by hand, because uGUI cannot wrap right-to-left text.")]
        [SerializeField, Min(10)] private int maxCharsPerLine = 75;

        /// <summary>Raised when the player presses the on-screen "new garden" button.</summary>
        public event Action NewGardenRequested;

        /// <summary>Raised when the player presses the on-screen "I did it" button.</summary>
        public event Action ManualRepetitionRequested;

        private void OnEnable()
        {
            if (newGardenButton != null)
                newGardenButton.onClick.AddListener(RaiseNewGarden);
            if (doneButton != null)
                doneButton.onClick.AddListener(RaiseManualRepetition);
            if (hintText != null)
                hintText.text = HebrewText.Display(hint, maxCharsPerLine);
            if (newGardenLabel != null)
                newGardenLabel.text = HebrewText.Display(newGardenCaption);
            if (doneLabel != null)
                doneLabel.text = HebrewText.Display(doneCaption);
            HideMessage();
        }

        private void OnDisable()
        {
            if (newGardenButton != null)
                newGardenButton.onClick.RemoveListener(RaiseNewGarden);
            if (doneButton != null)
                doneButton.onClick.RemoveListener(RaiseManualRepetition);
        }

        public void ShowSeed(int seed)
        {
            if (seedText != null)
                seedText.text = HebrewText.Display(string.Format(seedFormat, seed));
        }

        /// <summary>The counter, for example "3 מתוך 8".</summary>
        public void ShowProgress(int done, int total)
        {
            if (progressText != null)
                progressText.text = HebrewText.Display(string.Format(progressFormat, done, total));
        }

        /// <summary>The instruction for the next movement. An empty text hides it.</summary>
        public void ShowPrompt(string logicalText)
        {
            if (promptText != null)
                promptText.text = HebrewText.Display(logicalText, maxCharsPerLine);
        }

        public void ShowGoalMessage()
        {
            if (messageText != null)
                messageText.text = HebrewText.Display(goalMessage, maxCharsPerLine);
            if (messagePanel != null)
                messagePanel.SetActive(true);
        }

        public void HideMessage()
        {
            if (messagePanel != null)
                messagePanel.SetActive(false);
        }

        private void RaiseNewGarden() => NewGardenRequested?.Invoke();

        private void RaiseManualRepetition() => ManualRepetitionRequested?.Invoke();
    }
}
