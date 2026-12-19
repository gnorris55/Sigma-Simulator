using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// Phone app listing contacts. Up/Down picks a contact, Enter shows their card, Backspace goes back to the list.
    /// </summary>
    public class ContactsApp : PhoneApp
    {
        [SerializeField] Contact[] contacts;

        [Header("List")]
        [SerializeField] GameObject listView;
        [Tooltip("Inactive template with children Highlight (Image), Avatar (Image) > Initials (TMP), Name (TMP).")]
        [SerializeField] RectTransform rowTemplate;

        [Header("Contact card")]
        [SerializeField] GameObject detailView;
        [SerializeField] Image detailAvatar;
        [SerializeField] TMP_Text detailInitials;
        [SerializeField] TMP_Text detailName;
        [SerializeField] TMP_Text detailNumber;
        [SerializeField] TMP_Text detailNote;

        readonly List<GameObject> highlights = new List<GameObject>();
        int selected;

        public bool ShowingDetail => detailView.activeSelf;
        public Contact SelectedContact => contacts.Length > 0 ? contacts[selected] : null;

        void Awake()
        {
            rowTemplate.gameObject.SetActive(false);
            foreach (var c in contacts)
            {
                var row = Instantiate(rowTemplate, rowTemplate.parent);
                row.name = "Row " + c.displayName;
                row.gameObject.SetActive(true);
                row.Find("Avatar").GetComponent<Image>().color = c.avatarColor;
                row.Find("Avatar/Initials").GetComponent<TMP_Text>().text = c.Initials;
                row.Find("Name").GetComponent<TMP_Text>().text = c.displayName;
                highlights.Add(row.Find("Highlight").gameObject);
            }
        }

        public override void Open()
        {
            selected = 0;
            base.Open();
            ShowList();
        }

        public override bool Handle(PhoneButton button)
        {
            if (ShowingDetail)
            {
                if (button == PhoneButton.Back) { ShowList(); return true; }
                return true;
            }
            if (contacts.Length == 0) return false;
            switch (button)
            {
                case PhoneButton.Up: selected = (selected - 1 + contacts.Length) % contacts.Length; RefreshList(); return true;
                case PhoneButton.Down: selected = (selected + 1) % contacts.Length; RefreshList(); return true;
                case PhoneButton.Select: ShowDetail(contacts[selected]); return true;
                default: return false;
            }
        }

        void ShowList()
        {
            detailView.SetActive(false);
            listView.SetActive(true);
            RefreshList();
        }

        void RefreshList()
        {
            for (int i = 0; i < highlights.Count; i++) highlights[i].SetActive(i == selected);
        }

        void ShowDetail(Contact c)
        {
            listView.SetActive(false);
            detailView.SetActive(true);
            detailAvatar.color = c.avatarColor;
            detailInitials.text = c.Initials;
            detailName.text = c.displayName;
            detailNumber.text = c.phoneNumber;
            detailNote.text = c.note;
        }
    }
}
