using TMPro;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>A text that shows the wallet's balance, e.g. "$1,250" or "$42.10".</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class MoneyText : MonoBehaviour
    {
        [SerializeField] Wallet wallet;
        TMP_Text text;

        void OnEnable()
        {
            text = GetComponent<TMP_Text>();
            if (wallet == null) return;
            wallet.Changed += OnChanged;
            text.text = Wallet.Format(wallet.Cents);
        }

        void OnDisable() { if (wallet != null) wallet.Changed -= OnChanged; }

        void OnChanged(long balance, long change) => text.text = Wallet.Format(balance);
    }
}
