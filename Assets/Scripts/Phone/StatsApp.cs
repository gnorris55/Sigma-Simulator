using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Phone app listing the permanent stats. Up/Down picks a stat, Right (or Enter) raises it by one,
    /// Left lowers it by one.
    /// </summary>
    public class StatsApp : PhoneApp
    {
        [SerializeField] PermanentStats stats;
        [Tooltip("Inactive template with children Highlight (Image), Name (TMP), Value (TMP).")]
        [SerializeField] RectTransform rowTemplate;

        readonly List<GameObject> highlights = new List<GameObject>();
        readonly List<TMP_Text> values = new List<TMP_Text>();
        int selected;

        public PermanentStat SelectedStat => PermanentStats.All[selected];

        void Awake()
        {
            rowTemplate.gameObject.SetActive(false);
            foreach (var stat in PermanentStats.All)
            {
                var row = Instantiate(rowTemplate, rowTemplate.parent);
                row.name = "Row " + stat;
                row.gameObject.SetActive(true);
                row.Find("Name").GetComponent<TMP_Text>().text = PermanentStats.DisplayName(stat);
                values.Add(row.Find("Value").GetComponent<TMP_Text>());
                highlights.Add(row.Find("Highlight").gameObject);
            }
        }

        void OnEnable()
        {
            stats.Changed += OnChanged;
            Refresh();
        }

        void OnDisable() => stats.Changed -= OnChanged;

        void OnChanged(PermanentStat stat, int value) => Refresh();

        public override void Open()
        {
            selected = 0;
            base.Open();
            Refresh();
        }

        public override bool Handle(PhoneButton button)
        {
            int count = PermanentStats.All.Length;
            switch (button)
            {
                case PhoneButton.Up: selected = (selected - 1 + count) % count; Refresh(); return true;
                case PhoneButton.Down: selected = (selected + 1) % count; Refresh(); return true;
                case PhoneButton.Right:
                case PhoneButton.Select: stats.Increase(SelectedStat); return true;
                case PhoneButton.Left: stats.Decrease(SelectedStat); return true;
                default: return false;
            }
        }

        void Refresh()
        {
            for (int i = 0; i < values.Count; i++)
            {
                values[i].text = stats.Get(PermanentStats.All[i]).ToString();
                highlights[i].SetActive(i == selected);
            }
        }
    }
}
