using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// Tender, the dating app. Two tabs:
    ///   Discover: one profile card at a time. Left passes, Right likes, Down goes to Matches.
    ///             A like becomes a match by chance: see <see cref="DatingProfile.MatchChance"/>.
    ///   Matches:  Up/Down pick a match (Up past the top goes back to Discover), Enter shows their profile.
    /// Backspace steps back: profile → Matches → Discover → phone home.
    /// Who you've seen and matched with is saved with the game.
    /// </summary>
    public class TenderApp : PhoneApp
    {
        enum View { Discover, Matches, Profile }

        [SerializeField] PermanentStats stats;
        [SerializeField] DatingProfile[] profiles;

        [Header("Tabs")]
        [SerializeField] TMP_Text discoverTab;
        [SerializeField] TMP_Text matchesTab;
        [SerializeField] Color activeTab = Color.white;
        [SerializeField] Color inactiveTab = new Color(1f, 1f, 1f, 0.45f);

        [Header("Card (Discover and match profiles)")]
        [SerializeField] RectTransform card;
        [SerializeField] Image photo;
        [SerializeField] TMP_Text photoInitials;
        [SerializeField] TMP_Text nameAge;
        [SerializeField] TMP_Text details;
        [SerializeField] TMP_Text bio;
        [SerializeField] TMP_Text interests;
        [SerializeField] GameObject choiceButtons;
        [SerializeField] TMP_Text profileHint;
        [SerializeField] TMP_Text stamp;
        [SerializeField] GameObject emptyDeck;

        [Header("It's a match")]
        [SerializeField] GameObject matchOverlay;
        [SerializeField] TMP_Text matchText;

        [Header("Matches")]
        [SerializeField] GameObject matchesView;
        [Tooltip("Inactive template with children Highlight (Image), Avatar (Image) > Initials (TMP), Name (TMP), Detail (TMP).")]
        [SerializeField] RectTransform matchRowTemplate;
        [SerializeField] GameObject noMatches;

        [Header("Feel")]
        [SerializeField] float swipeSeconds = 0.22f;
        [SerializeField] Color likeColor = new Color(0.2f, 0.8f, 0.45f);
        [SerializeField] Color passColor = new Color(0.95f, 0.3f, 0.3f);

        readonly List<string> seen = new List<string>();
        readonly List<string> matches = new List<string>();
        readonly List<GameObject> matchRows = new List<GameObject>();
        View view;
        int selectedMatch;
        float swipe = 1f;      // 0..1 while a card flies off; 1 when idle
        int swipeDirection;    // -1 pass, +1 like
        DatingProfile pendingMatch;

        public IReadOnlyList<string> Seen => seen;
        public IReadOnlyList<string> Matches => matches;
        public DatingProfile Current { get; private set; }
        public bool ShowingMatch => matchOverlay.activeSelf;
        public string ViewName => view.ToString();

        /// <summary>Restore saved progress.</summary>
        public void SetState(IEnumerable<string> seenIds, IEnumerable<string> matchIds)
        {
            seen.Clear(); matches.Clear();
            if (seenIds != null) seen.AddRange(seenIds);
            if (matchIds != null) matches.AddRange(matchIds);
            Current = NextProfile();
        }

        public override void Open()
        {
            base.Open();
            matchOverlay.SetActive(false);
            FinishSwipe();
            Show(View.Discover);
        }

        public override bool Handle(PhoneButton button)
        {
            if (matchOverlay.activeSelf)
            {
                matchOverlay.SetActive(false);
                if (button == PhoneButton.Select) { selectedMatch = 0; Show(View.Matches); }
                return true;
            }
            switch (view)
            {
                case View.Discover:
                    if (button == PhoneButton.Back) return false;
                    if (button == PhoneButton.Down) { Show(View.Matches); return true; }
                    if (button == PhoneButton.Left) Decide(false);
                    else if (button == PhoneButton.Right) Decide(true);
                    return true;

                case View.Matches:
                    if (button == PhoneButton.Back) { Show(View.Discover); return true; }
                    if (button == PhoneButton.Up)
                    {
                        if (selectedMatch <= 0) Show(View.Discover);
                        else { selectedMatch--; RefreshMatches(); }
                    }
                    else if (button == PhoneButton.Down && selectedMatch < matches.Count - 1) { selectedMatch++; RefreshMatches(); }
                    else if (button == PhoneButton.Select && matches.Count > 0) Show(View.Profile);
                    return true;

                default:   // Profile
                    if (button == PhoneButton.Back) Show(View.Matches);
                    return true;
            }
        }

        void Decide(bool like)
        {
            FinishSwipe();
            if (Current == null) return;
            var profile = Current;
            seen.Add(profile.Id);
            if (like && Random.value < profile.MatchChance(stats.Get(PermanentStat.FacialAttractiveness)))
            {
                matches.Add(profile.Id);
                pendingMatch = profile;
            }
            swipeDirection = like ? 1 : -1;
            swipe = 0f;
            stamp.gameObject.SetActive(true);
            stamp.text = like ? "LIKE" : "PASS";
            stamp.color = like ? likeColor : passColor;
            stamp.rectTransform.localEulerAngles = new Vector3(0f, 0f, like ? 12f : -12f);
        }

        void Update()
        {
            if (swipe >= 1f) return;
            swipe = Mathf.Min(1f, swipe + Time.unscaledDeltaTime / Mathf.Max(0.01f, swipeSeconds));
            float eased = swipe * swipe;
            card.anchoredPosition = new Vector2(swipeDirection * 420f * eased, -40f * eased);
            card.localEulerAngles = new Vector3(0f, 0f, -swipeDirection * 14f * eased);
            if (swipe >= 1f) FinishSwipe();
        }

        /// <summary>Land the card that is flying off (if any) and show the next one.</summary>
        void FinishSwipe()
        {
            bool wasSwiping = swipe < 1f;
            swipe = 1f;
            card.anchoredPosition = Vector2.zero;
            card.localEulerAngles = Vector3.zero;
            stamp.gameObject.SetActive(false);
            if (!wasSwiping && Current != null && !seen.Contains(Current.Id)) return;
            Current = NextProfile();
            if (view == View.Discover) ShowCard(Current, true);
            if (pendingMatch != null)
            {
                matchText.text = $"You and {pendingMatch.displayName} liked each other.";
                matchOverlay.SetActive(true);
                pendingMatch = null;
            }
        }

        DatingProfile NextProfile()
        {
            foreach (var p in profiles)
                if (p != null && !seen.Contains(p.Id)) return p;
            return null;
        }

        void Show(View v)
        {
            view = v;
            bool matchesTabActive = v != View.Discover;
            discoverTab.color = matchesTabActive ? inactiveTab : activeTab;
            matchesTab.color = matchesTabActive ? activeTab : inactiveTab;
            matchesTab.text = "Matches (" + matches.Count + ")";
            matchesView.SetActive(v == View.Matches);
            switch (v)
            {
                case View.Discover:
                    if (Current == null || seen.Contains(Current.Id)) Current = NextProfile();
                    ShowCard(Current, true);
                    break;
                case View.Matches:
                    card.gameObject.SetActive(false);
                    emptyDeck.SetActive(false);
                    selectedMatch = Mathf.Clamp(selectedMatch, 0, Mathf.Max(0, matches.Count - 1));
                    RebuildMatches();
                    break;
                case View.Profile:
                    ShowCard(SelectedMatch, false);
                    break;
            }
        }

        void ShowCard(DatingProfile p, bool deciding)
        {
            card.gameObject.SetActive(p != null);
            emptyDeck.SetActive(p == null && deciding);
            if (p == null) return;
            photo.color = p.photoColor;
            photoInitials.text = p.Initials;
            nameAge.text = $"{p.displayName}, {p.age}";
            details.text = string.IsNullOrEmpty(p.job) ? $"{p.distanceKm} km away" : $"{p.job}  \u00B7  {p.distanceKm} km away";
            bio.text = p.bio;
            interests.text = p.interests;
            choiceButtons.SetActive(deciding);
            profileHint.gameObject.SetActive(!deciding);
        }

        void RebuildMatches()
        {
            foreach (var row in matchRows) Destroy(row);
            matchRows.Clear();
            matchRowTemplate.gameObject.SetActive(false);
            noMatches.SetActive(matches.Count == 0);
            // Newest first.
            for (int i = matches.Count - 1; i >= 0; i--)
            {
                var p = Find(matches[i]);
                var row = Instantiate(matchRowTemplate, matchRowTemplate.parent);
                row.name = "Match " + (p != null ? p.displayName : matches[i]);
                row.gameObject.SetActive(true);
                row.Find("Avatar").GetComponent<Image>().color = p != null ? p.photoColor : Color.gray;
                row.Find("Avatar/Initials").GetComponent<TMP_Text>().text = p != null ? p.Initials : "?";
                row.Find("Name").GetComponent<TMP_Text>().text = p != null ? $"{p.displayName}, {p.age}" : matches[i];
                row.Find("Detail").GetComponent<TMP_Text>().text = i == matches.Count - 1 ? "New match" : "Matched";
                matchRows.Add(row.gameObject);
            }
            RefreshMatches();
        }

        /// <summary>The highlighted match. Rows are newest first and the selection counts from the top row.</summary>
        public DatingProfile SelectedMatch => matches.Count == 0 ? null : Find(matches[matches.Count - 1 - selectedMatch]);

        void RefreshMatches()
        {
            for (int i = 0; i < matchRows.Count; i++)
                matchRows[i].transform.Find("Highlight").gameObject.SetActive(i == selectedMatch);
        }

        DatingProfile Find(string id)
        {
            foreach (var p in profiles) if (p != null && p.Id == id) return p;
            return null;
        }
    }
}
