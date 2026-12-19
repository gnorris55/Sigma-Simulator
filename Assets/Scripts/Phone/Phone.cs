using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// The player's phone. It slides up from the bottom-right corner and never pauses the game: you can keep walking
    /// (WASD) and looking (mouse) while using it. Up arrow takes it out; arrows move, Enter opens, Backspace goes back,
    /// and Backspace on the home screen puts it away. Gamepad: D-pad up, D-pad, A, B.
    /// </summary>
    public class Phone : MonoBehaviour
    {
        [Header("Parts")]
        [SerializeField] RectTransform body;
        [SerializeField] GameObject homeScreen;
        [Tooltip("Inactive template with children Highlight (Image), Icon (Image) > Glyph (TMP), Name (TMP).")]
        [SerializeField] RectTransform iconTemplate;
        [SerializeField] TMP_Text clock;
        [SerializeField] TMP_Text title;
        [SerializeField] PhoneApp[] apps;

        [Header("Behaviour")]
        [SerializeField] int columns = 3;
        [SerializeField] float slideSeconds = 0.18f;
        [Tooltip("How far below its open position the phone sits when put away.")]
        [SerializeField] float hiddenOffset = -800f;
        [SerializeField] string homeTitle = "Home";

        readonly List<GameObject> iconHighlights = new List<GameObject>();
        Vector2 openPosition;
        float shown;          // 0 = away, 1 = out
        int selectedIcon;
        PhoneApp current;

        public bool IsOpen { get; private set; }
        public PhoneApp CurrentApp => current;
        public int SelectedIcon => selectedIcon;

        void Awake()
        {
            openPosition = body.anchoredPosition;
            iconTemplate.gameObject.SetActive(false);
            foreach (var app in apps)
            {
                var icon = Instantiate(iconTemplate, iconTemplate.parent);
                icon.name = "Icon " + app.AppName;
                icon.gameObject.SetActive(true);
                icon.Find("Icon").GetComponent<Image>().color = app.IconColor;
                icon.Find("Icon/Glyph").GetComponent<TMP_Text>().text = app.IconGlyph;
                icon.Find("Name").GetComponent<TMP_Text>().text = app.AppName;
                iconHighlights.Add(icon.Find("Highlight").gameObject);
                app.Close();
            }
            ShowHome();
            Place();
        }

        void Update()
        {
            float target = IsOpen ? 1f : 0f;
            shown = Mathf.MoveTowards(shown, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, slideSeconds));
            Place();
            if (clock != null) clock.text = GameClock.Current != null ? GameClock.Current.TimeText : DateTime.Now.ToString("HH:mm");

            if (PauseMenu.GamePaused) return;
            var button = ReadButton();
            if (button.HasValue) Press(button.Value);
        }

        /// <summary>Act on one phone button, exactly as if it was pressed.</summary>
        public void Press(PhoneButton button)
        {
            if (!IsOpen)
            {
                if (button == PhoneButton.Up) Open();
                return;
            }
            if (current != null)
            {
                if (!current.Handle(button) && button == PhoneButton.Back) ShowHome();
                return;
            }
            switch (button)
            {
                case PhoneButton.Left: SelectIcon(selectedIcon - 1); break;
                case PhoneButton.Right: SelectIcon(selectedIcon + 1); break;
                case PhoneButton.Up: SelectIcon(selectedIcon - columns); break;
                case PhoneButton.Down: SelectIcon(selectedIcon + columns); break;
                case PhoneButton.Select: OpenApp(selectedIcon); break;
                case PhoneButton.Back: Close(); break;
            }
        }

        public void Open()
        {
            IsOpen = true;
            ShowHome();
        }

        public void Close()
        {
            IsOpen = false;
            ShowHome();
        }

        public void OpenApp(int index)
        {
            if (index < 0 || index >= apps.Length) return;
            homeScreen.SetActive(false);
            current = apps[index];
            current.Open();
            title.text = current.AppName;
        }

        void ShowHome()
        {
            if (current != null) current.Close();
            current = null;
            homeScreen.SetActive(true);
            title.text = homeTitle;
            SelectIcon(selectedIcon);
        }

        void SelectIcon(int index)
        {
            if (apps.Length == 0) return;
            if (index < 0 || index >= apps.Length) index = Mathf.Clamp(selectedIcon, 0, apps.Length - 1);
            selectedIcon = index;
            for (int i = 0; i < iconHighlights.Count; i++) iconHighlights[i].SetActive(i == selectedIcon);
        }

        void Place()
        {
            float eased = shown * shown * (3f - 2f * shown);
            body.anchoredPosition = openPosition + new Vector2(0f, hiddenOffset * (1f - eased));
        }

        static PhoneButton? ReadButton()
        {
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.upArrowKey.wasPressedThisFrame) return PhoneButton.Up;
                if (k.downArrowKey.wasPressedThisFrame) return PhoneButton.Down;
                if (k.leftArrowKey.wasPressedThisFrame) return PhoneButton.Left;
                if (k.rightArrowKey.wasPressedThisFrame) return PhoneButton.Right;
                if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) return PhoneButton.Select;
                if (k.backspaceKey.wasPressedThisFrame) return PhoneButton.Back;
            }
            var g = Gamepad.current;
            if (g != null)
            {
                if (g.dpad.up.wasPressedThisFrame) return PhoneButton.Up;
                if (g.dpad.down.wasPressedThisFrame) return PhoneButton.Down;
                if (g.dpad.left.wasPressedThisFrame) return PhoneButton.Left;
                if (g.dpad.right.wasPressedThisFrame) return PhoneButton.Right;
                if (g.buttonSouth.wasPressedThisFrame) return PhoneButton.Select;
                if (g.buttonEast.wasPressedThisFrame) return PhoneButton.Back;
            }
            return null;
        }
    }
}
