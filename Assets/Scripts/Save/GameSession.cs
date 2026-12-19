using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SigmaSimulator
{
    /// <summary>
    /// Lives in every playable scene (inside the Gameplay prefab). Applies a loaded save or a door trip when the
    /// scene starts, saves on request (Save buttons call <see cref="SaveGame"/>), and carries the game state through
    /// doors (<see cref="TravelTo"/>).
    /// </summary>
    public class GameSession : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] PermanentStats stats;
        [SerializeField] UnityEngine.UI.Button saveButton;
        [SerializeField] TMP_Text saveButtonLabel;
        [SerializeField] float savedMessageSeconds = 1.5f;
        [SerializeField] TenderApp tender;

        public string LastSavePath { get; private set; }

        void Start()
        {
            var pending = SaveSystem.TakePendingLoad();
            if (pending != null) Apply(pending);
            if (saveButton != null) saveButton.onClick.AddListener(() => SaveGame());
        }

        /// <summary>The current game state.</summary>
        public SaveData Capture()
        {
            var data = new SaveData
            {
                scene = SceneManager.GetActiveScene().name,
                playerPosition = player.transform.position,
                playerYaw = player.transform.eulerAngles.y,
            };
            foreach (var stat in PermanentStats.All)
                data.permanentStats.Add(new SaveData.StatValue { stat = stat.ToString(), value = stats.Get(stat) });
            if (tender != null)
            {
                data.tenderSeen.AddRange(tender.Seen);
                data.tenderMatches.AddRange(tender.Matches);
            }
            var clock = GameClock.Current;
            if (clock != null) { data.day = clock.Day; data.hours = clock.Hours; }
            var wallet = player.GetComponent<Wallet>();
            if (wallet != null) { data.moneyCents = wallet.Cents; data.money = (int)(wallet.Cents / 100); }
            if (Market.Current != null) Market.Current.Capture(data.market);
            var portfolio = player.GetComponent<Portfolio>();
            if (portfolio != null) portfolio.Capture(data.holdings);
            return data;
        }

        public string SaveGame()
        {
            LastSavePath = SaveSystem.Save(Capture());
            if (saveButtonLabel != null) StartCoroutine(ShowSaved());
            return LastSavePath;
        }

        /// <summary>Load another scene and appear at its spawn point, keeping stats.</summary>
        public void TravelTo(string scene, string spawnId)
        {
            var data = Capture();
            data.scene = scene;
            data.spawnPoint = spawnId;
            SaveSystem.Travel(data, scene);
        }

        public void Apply(SaveData data)
        {
            foreach (var entry in data.permanentStats)
                if (Enum.TryParse(entry.stat, out PermanentStat stat))
                    stats.Set(stat, entry.value);
            if (tender != null) tender.SetState(data.tenderSeen, data.tenderMatches);
            if (data.day > 0 && GameClock.Current != null) GameClock.Current.Set(data.day, data.hours);
            var wallet = player.GetComponent<Wallet>();
            if (wallet != null) wallet.SetCents(data.WalletCents);
            if (Market.Current != null && data.market.Count > 0) Market.Current.Restore(data.market);
            var portfolio = player.GetComponent<Portfolio>();
            if (portfolio != null) portfolio.Restore(data.holdings, Market.Current);

            var spawn = string.IsNullOrEmpty(data.spawnPoint) ? null : SpawnPoint.Find(data.spawnPoint);
            if (spawn == null && !string.IsNullOrEmpty(data.spawnPoint))
                Debug.LogWarning($"No SpawnPoint '{data.spawnPoint}' in {SceneManager.GetActiveScene().name}.");

            if (spawn == null && string.IsNullOrEmpty(data.spawnPoint) && !IsBlocked(data.playerPosition))
            {
                player.Teleport(data.playerPosition, data.playerYaw);
                return;
            }
            // A saved spot that is now inside a wall (e.g. a save from before the buildings were solid) or a missing
            // spawn point: fall back to the scene's fallback spawn.
            if (spawn == null) spawn = SpawnPoint.Find(FallbackSpawn) ?? FindAnyObjectByType<SpawnPoint>();
            if (spawn != null) player.Teleport(spawn.transform.position, spawn.transform.eulerAngles.y);
        }

        /// <summary>Spawn point used when a saved position is unusable. In interiors there is only one spawn point.</summary>
        const string FallbackSpawn = "Home_Outside";

        bool IsBlocked(Vector3 position)
        {
            var cc = player.GetComponent<CharacterController>();
            float r = cc != null ? cc.radius : 0.35f, h = cc != null ? cc.height : 1.8f;
            var hits = Physics.OverlapCapsule(position + Vector3.up * (r + 0.1f), position + Vector3.up * (h - r), r,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
                if (!hit.transform.IsChildOf(player.transform)) return true;
            return false;
        }

        IEnumerator ShowSaved()
        {
            string original = saveButtonLabel.text == "Saved" ? "Save" : saveButtonLabel.text;
            saveButtonLabel.text = "Saved";
            yield return new WaitForSecondsRealtime(savedMessageSeconds);
            saveButtonLabel.text = original;
        }
    }
}
