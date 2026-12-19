using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// Esc (or a gamepad's Start) pauses the game: time stops, the mouse is freed and the pause panel shows
    /// Resume, Save and Main Menu. While paused, the HUD's stat buttons and Save button can be clicked too.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] GameObject pausePanel;
        [SerializeField] Button resumeButton;
        [SerializeField] Button saveButton;
        [SerializeField] TMP_Text saveButtonLabel;
        [SerializeField] Button mainMenuButton;
        [SerializeField] PlayerController player;
        [SerializeField] GameSession session;
        [SerializeField] float savedMessageSeconds = 1.5f;

        public bool IsPaused { get; private set; }

        /// <summary>True while any pause menu has the game paused (the phone ignores input then).</summary>
        public static bool GamePaused { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => GamePaused = false;

        void Start()
        {
            resumeButton.onClick.AddListener(() => SetPaused(false));
            saveButton.onClick.AddListener(Save);
            mainMenuButton.onClick.AddListener(GoToMainMenu);
            SetPaused(false);
        }

        void Update()
        {
            bool toggle = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                       || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
            if (toggle) SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            GamePaused = paused;
            pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;
            if (player != null) player.SetInputEnabled(!paused);
        }

        public void Save()
        {
            session.SaveGame();
            StopAllCoroutines();
            StartCoroutine(ShowSaved());
        }

        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SaveSystem.MenuScene);
        }

        void OnDestroy()   // never leave the next scene frozen
        {
            Time.timeScale = 1f;
            GamePaused = false;
        }

        IEnumerator ShowSaved()
        {
            saveButtonLabel.text = "Saved";
            yield return new WaitForSecondsRealtime(savedMessageSeconds);
            saveButtonLabel.text = "Save";
        }
    }
}
