using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// The player's E button (gamepad: X/West). Shows "Press E to ..." for the best <see cref="IInteractable"/> in
    /// reach and uses it when E is pressed. While a conversation is open, E moves it on instead. Runs timed
    /// activities (<see cref="StartActivity"/>): shows their label and a progress bar while the player holds still.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] TMP_Text promptText;
        [Tooltip("Shown while something is in reach. Defaults to the prompt text's own object.")]
        [SerializeField] GameObject promptRoot;
        [Tooltip("Progress bar shown during timed activities (its fill stretches from the left).")]
        [SerializeField] RectTransform progressFill;
        [SerializeField] DialogueBox dialogue;
        [Tooltip("Where the player is looking from; used to prefer things in front of them.")]
        [SerializeField] Transform view;

        PlayerController controller;
        string activityLabel;
        float activityDuration, activityTime;
        bool activityLocksMovement;
        Action activityDone, activityCancelled;

        public IInteractable Current { get; private set; }
        public DialogueBox Dialogue => dialogue;
        public bool Busy => activityDone != null;
        public float ActivityProgress => Busy ? Mathf.Clamp01(activityTime / Mathf.Max(0.0001f, activityDuration)) : 0f;
        public string ActivityLabel => Busy ? activityLabel : null;

        void Awake() => controller = GetComponent<PlayerController>();

        void OnDisable() => CancelActivity();

        void Update()
        {
            if (Busy)
            {
                UpdateActivity();
                return;
            }

            bool talking = dialogue != null && dialogue.IsOpen;
            var forward = (view != null ? view : transform).forward;
            Current = PauseMenu.GamePaused || talking ? null : Interactables.Best(transform.position, forward);
            ShowPrompt(Current != null ? "Press E to " + Current.Prompt : null, -1f);

            if (!PauseMenu.GamePaused && PressedE()) PressInteract();
        }

        /// <summary>Exactly what pressing E does (also handy in tests).</summary>
        public void PressInteract()
        {
            if (Busy) return;
            if (dialogue != null && dialogue.IsOpen) dialogue.Advance();
            else Current?.Interact(this);
        }

        /// <summary>
        /// Do something that takes <paramref name="seconds"/> of game time. <paramref name="onDone"/> runs at the end;
        /// <paramref name="onCancelled"/> if it's interrupted (scene change, <see cref="CancelActivity"/>).
        /// </summary>
        public void StartActivity(string label, float seconds, bool lockMovement, Action onDone, Action onCancelled = null)
        {
            CancelActivity();
            activityLabel = label;
            activityDuration = seconds;
            activityTime = 0f;
            activityLocksMovement = lockMovement;
            activityDone = onDone ?? (() => { });
            activityCancelled = onCancelled;
            Current = null;
            if (lockMovement && controller != null) controller.MovementLocked = true;
            UpdateActivity();
        }

        public void CancelActivity()
        {
            if (!Busy) return;
            var cancelled = activityCancelled;
            EndActivity();
            cancelled?.Invoke();
        }

        void UpdateActivity()
        {
            activityTime += Time.deltaTime;   // scaled: stops while paused
            ShowPrompt(activityLabel + "...", ActivityProgress);
            if (activityTime < activityDuration) return;
            var done = activityDone;
            EndActivity();
            done();
        }

        void EndActivity()
        {
            if (activityLocksMovement && controller != null) controller.MovementLocked = false;
            activityDone = null;
            activityCancelled = null;
            ShowPrompt(null, -1f);
        }

        void ShowPrompt(string text, float progress)
        {
            if (promptText == null) return;
            bool show = text != null;
            var root = promptRoot != null ? promptRoot : promptText.gameObject;
            if (root.activeSelf != show) root.SetActive(show);
            if (show) promptText.text = text;
            if (progressFill != null)
            {
                bool bar = progress >= 0f;
                var barRoot = progressFill.parent.gameObject;
                if (barRoot.activeSelf != bar) barRoot.SetActive(bar);
                if (bar) progressFill.anchorMax = new Vector2(progress, 1f);
            }
        }

        static bool PressedE() =>
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame);
    }
}
