using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// Main menu: New Game starts fresh, Resume Game loads the newest save,
    /// Load Game lists saves (newest first) to pick from.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [Header("Main panel")]
        [SerializeField] GameObject mainPanel;
        [SerializeField] Button newGameButton;
        [SerializeField] Button resumeButton;
        [SerializeField] Button loadButton;
        [SerializeField] TMP_Text resumeDetail;

        [Header("Load panel")]
        [SerializeField] GameObject loadPanel;
        [SerializeField] Button saveEntryTemplate;
        [SerializeField] Button backButton;
        [Tooltip("How many of the newest saves to list.")]
        [SerializeField] int maxListed = 8;

        List<SaveFile> saves = new List<SaveFile>();
        readonly List<GameObject> entries = new List<GameObject>();

        void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            newGameButton.onClick.AddListener(SaveSystem.StartNewGame);
            resumeButton.onClick.AddListener(ResumeGame);
            loadButton.onClick.AddListener(ShowLoadPanel);
            backButton.onClick.AddListener(ShowMainPanel);
            saveEntryTemplate.gameObject.SetActive(false);

            RefreshSaves();
            ShowMainPanel();
        }

        public void RefreshSaves()
        {
            saves = SaveSystem.List();
            bool any = saves.Count > 0;
            resumeButton.interactable = any;
            loadButton.interactable = any;
            resumeDetail.text = any ? "Last saved " + SaveSystem.Describe(saves[0].Data) : "No saves yet";
        }

        public void ResumeGame()
        {
            if (saves.Count > 0) SaveSystem.LoadGame(saves[0].Data);
        }

        public void ShowMainPanel()
        {
            loadPanel.SetActive(false);
            mainPanel.SetActive(true);
        }

        public void ShowLoadPanel()
        {
            foreach (var e in entries) Destroy(e);
            entries.Clear();

            for (int i = 0; i < saves.Count && i < maxListed; i++)
            {
                var data = saves[i].Data;
                var entry = Instantiate(saveEntryTemplate, saveEntryTemplate.transform.parent);
                entry.name = "Save " + (i + 1);
                entry.gameObject.SetActive(true);
                entry.GetComponentInChildren<TMP_Text>().text = SaveSystem.Describe(data);
                entry.onClick.AddListener(() => SaveSystem.LoadGame(data));
                entries.Add(entry.gameObject);
            }
            backButton.transform.SetAsLastSibling();

            mainPanel.SetActive(false);
            loadPanel.SetActive(true);
        }
    }
}
