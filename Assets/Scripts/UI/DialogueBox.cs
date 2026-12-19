using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// The conversation box at the bottom of the screen. Shows a speaker's lines one at a time, typed out;
    /// <see cref="Advance"/> (E) finishes the typing, then moves to the next line, then closes. Walking away closes it.
    /// Doesn't pause the game.
    /// </summary>
    public class DialogueBox : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text speakerName;
        [SerializeField] TMP_Text body;
        [SerializeField] TMP_Text hint;
        [Tooltip("Optional strip tinted with the speaker's colour.")]
        [SerializeField] Image accent;
        [SerializeField] Transform player;
        [SerializeField] float charactersPerSecond = 45f;
        [Tooltip("The conversation ends if the player gets further than this from the speaker.")]
        [SerializeField] float walkAwayDistance = 5f;

        readonly List<string> lines = new List<string>();
        int index;
        float typed;
        Transform speaker;
        Action onClosed;

        public bool IsOpen => panel.activeSelf;
        public string Speaker => speakerName.text;
        public string CurrentLine => IsOpen && index < lines.Count ? lines[index] : null;
        public int LineIndex => index;
        public bool LineFinished => body.maxVisibleCharacters >= body.textInfo.characterCount;

        void Awake() => panel.SetActive(false);

        /// <summary>Open a conversation. <paramref name="onClosed"/> runs when it ends for any reason.</summary>
        public void Show(string speakerDisplayName, Color color, IReadOnlyList<string> speech, Transform speakerTransform, Action onClosed)
        {
            if (IsOpen) Close();
            lines.Clear();
            if (speech != null) foreach (var l in speech) if (!string.IsNullOrWhiteSpace(l)) lines.Add(l);
            if (lines.Count == 0) lines.Add("...");
            speakerName.text = speakerDisplayName;
            speakerName.color = Color.Lerp(color, Color.white, 0.6f);
            if (accent != null) accent.color = color;
            speaker = speakerTransform;
            this.onClosed = onClosed;
            index = 0;
            panel.SetActive(true);
            ShowLine();
        }

        public void Advance()
        {
            if (!IsOpen) return;
            if (!LineFinished) { typed = float.MaxValue; body.maxVisibleCharacters = int.MaxValue; UpdateHint(); return; }
            index++;
            if (index >= lines.Count) Close();
            else ShowLine();
        }

        public void Close()
        {
            if (!IsOpen) return;
            panel.SetActive(false);
            speaker = null;
            var callback = onClosed;
            onClosed = null;
            callback?.Invoke();
        }

        void ShowLine()
        {
            body.text = lines[index];
            body.maxVisibleCharacters = 0;
            body.ForceMeshUpdate();
            typed = 0f;
            UpdateHint();
        }

        void Update()
        {
            if (!IsOpen) return;
            if (speaker == null || (player != null && FlatDistance(player.position, speaker.position) > walkAwayDistance))
            {
                Close();
                return;
            }
            if (PauseMenu.GamePaused || LineFinished) return;
            typed += Time.unscaledDeltaTime * charactersPerSecond;
            body.maxVisibleCharacters = Mathf.FloorToInt(typed);
            if (LineFinished) UpdateHint();
        }

        void UpdateHint() =>
            hint.text = !LineFinished ? "E: skip" : index < lines.Count - 1 ? "E: next" : "E: close";

        static float FlatDistance(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }
    }
}
