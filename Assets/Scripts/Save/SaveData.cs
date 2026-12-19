using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>Everything one save file holds. Stored as JSON; stats are stored by name so adding stats later is safe.</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public string savedAt;          // ISO 8601, local time
        public string scene;
        [Tooltip("When set (walking through a door), the player appears at this SpawnPoint instead of playerPosition.")]
        public string spawnPoint;
        [Tooltip("Tender: ids of profiles already swiped on, and of matches (oldest first).")]
        public List<string> tenderSeen = new List<string>();
        public List<string> tenderMatches = new List<string>();
        [Tooltip("Game clock. day 0 means an old save without a time: the clock keeps its start time.")]
        public int day;
        public float hours;
        [Tooltip("Old saves: whole dollars. New saves also write moneyCents, which wins when present.")]
        public int money;
        public long moneyCents = -1;

        /// <summary>The wallet balance in cents, reading old dollar-only saves too.</summary>
        public long WalletCents => moneyCents >= 0 ? moneyCents : money * 100L;
        [Tooltip("Market prices (empty in old saves: prices start fresh) and the player's investments.")]
        public List<AssetPrice> market = new List<AssetPrice>();
        public List<Holding> holdings = new List<Holding>();
        public Vector3 playerPosition;
        public float playerYaw;
        public List<StatValue> permanentStats = new List<StatValue>();

        [Serializable]
        public struct StatValue
        {
            public string stat;
            public int value;
        }

        [Serializable]
        public class AssetPrice
        {
            public string ticker;
            public float price;
            public List<float> history = new List<float>();
        }

        [Serializable]
        public struct Holding
        {
            public string ticker;
            public double shares;
        }

        public DateTime SavedAtTime =>
            DateTime.TryParse(savedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var t) ? t : DateTime.MinValue;
    }
}
