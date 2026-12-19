using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// Phone app for money and investing. The list shows your cash, what your investments are worth, and every stock
    /// and coin with its price and 1-hour change; Up/Down picks one, Enter opens it. The detail view shows a 24-hour
    /// chart, what you own, and trades (Up/Down pick, Enter does it). Backspace goes back.
    /// </summary>
    public class FinanceApp : PhoneApp
    {
        [SerializeField] Market market;
        [SerializeField] Portfolio portfolio;

        [Header("List view")]
        [SerializeField] GameObject listView;
        [SerializeField] TMP_Text cashText;
        [SerializeField] TMP_Text summaryText;
        [Tooltip("Inactive section heading (TMP) to copy for STOCKS / CRYPTO.")]
        [SerializeField] TMP_Text sectionTemplate;
        [Tooltip("Inactive row with children Highlight (Image), Ticker, Sub, Price, Change (TMP).")]
        [SerializeField] RectTransform rowTemplate;

        [Header("Detail view")]
        [SerializeField] GameObject detailView;
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text priceText;
        [SerializeField] TMP_Text changeText;
        [SerializeField] RectTransform chart;
        [Tooltip("Inactive Image copied for each chart bar.")]
        [SerializeField] Image barTemplate;
        [SerializeField] TMP_Text ownedText;
        [SerializeField] TMP_Text detailCashText;
        [Tooltip("Inactive row with children Highlight (Image), Label (TMP).")]
        [SerializeField] RectTransform actionTemplate;
        [SerializeField] TMP_Text statusText;

        // Stocks trade in whole shares at the listed price; crypto by dollar amount.
        enum TradeKind { BuyShares, BuyMaxShares, SellShares, BuyAmount, BuyAllCash, SellAmount, SellAll }
        struct Trade { public TradeKind kind; public long amount; public bool buying; }
        const int TradeCount = 5;
        static readonly Trade[] StockTrades =
        {
            new Trade { kind = TradeKind.BuyShares, amount = 1, buying = true },
            new Trade { kind = TradeKind.BuyShares, amount = 10, buying = true },
            new Trade { kind = TradeKind.BuyMaxShares, buying = true },
            new Trade { kind = TradeKind.SellShares, amount = 1 },
            new Trade { kind = TradeKind.SellAll },
        };
        static readonly Trade[] CryptoTrades =
        {
            new Trade { kind = TradeKind.BuyAmount, amount = 1000, buying = true },
            new Trade { kind = TradeKind.BuyAmount, amount = 10000, buying = true },
            new Trade { kind = TradeKind.BuyAllCash, buying = true },
            new Trade { kind = TradeKind.SellAmount, amount = 1000 },
            new Trade { kind = TradeKind.SellAll },
        };
        static Trade[] TradesFor(MarketAsset a) => a.wholeShares ? StockTrades : CryptoTrades;

        class Row { public MarketAsset asset; public GameObject highlight; public TMP_Text sub, price, change; }
        readonly List<Row> rows = new List<Row>();
        readonly List<Image> bars = new List<Image>();
        readonly List<(GameObject highlight, TMP_Text label)> actions = new List<(GameObject, TMP_Text)>();
        int selectedRow, selectedAction;
        MarketAsset openAsset;

        public MarketAsset OpenAsset => openAsset;
        public MarketAsset SelectedAsset => rows.Count > 0 ? rows[selectedRow].asset : null;
        public string Status => statusText != null ? statusText.text : "";

        void Awake()
        {
            rowTemplate.gameObject.SetActive(false);
            sectionTemplate.gameObject.SetActive(false);
            actionTemplate.gameObject.SetActive(false);
            barTemplate.gameObject.SetActive(false);

            foreach (AssetKind kind in Enum.GetValues(typeof(AssetKind)))
            {
                bool any = false;
                foreach (var a in market.Assets)
                {
                    if (a.kind != kind) continue;
                    if (!any)
                    {
                        var heading = Instantiate(sectionTemplate, sectionTemplate.transform.parent);
                        heading.gameObject.SetActive(true);
                        heading.text = kind == AssetKind.Stock ? "STOCKS" : "CRYPTO";
                        any = true;
                    }
                    var r = Instantiate(rowTemplate, rowTemplate.parent);
                    r.name = "Row " + a.ticker;
                    r.gameObject.SetActive(true);
                    r.Find("Ticker").GetComponent<TMP_Text>().text = a.ticker;
                    rows.Add(new Row
                    {
                        asset = a,
                        highlight = r.Find("Highlight").gameObject,
                        sub = r.Find("Sub").GetComponent<TMP_Text>(),
                        price = r.Find("Price").GetComponent<TMP_Text>(),
                        change = r.Find("Change").GetComponent<TMP_Text>(),
                    });
                }
            }
            for (int i = 0; i < Market.HistoryHours; i++)
            {
                var b = Instantiate(barTemplate, chart);
                b.gameObject.SetActive(true);
                bars.Add(b);
            }
            for (int i = 0; i < TradeCount; i++)   // labels depend on the asset; set in RefreshDetail
            {
                var a = Instantiate(actionTemplate, actionTemplate.parent);
                a.gameObject.SetActive(true);
                actions.Add((a.Find("Highlight").gameObject, a.Find("Label").GetComponent<TMP_Text>()));
            }
        }

        void OnEnable()
        {
            market.Ticked += Refresh;
            portfolio.Changed += Refresh;
            portfolio.Wallet.Changed += OnMoney;
            Refresh();
        }

        void OnDisable()
        {
            if (market != null) market.Ticked -= Refresh;
            if (portfolio != null) { portfolio.Changed -= Refresh; portfolio.Wallet.Changed -= OnMoney; }
        }

        void OnMoney(long balance, long change) => Refresh();

        public override void Open()
        {
            openAsset = null;
            statusText.text = "";
            base.Open();
            Refresh();
        }

        public override bool Handle(PhoneButton button)
        {
            if (openAsset == null)
            {
                switch (button)
                {
                    case PhoneButton.Up: selectedRow = (selectedRow - 1 + rows.Count) % rows.Count; Refresh(); return true;
                    case PhoneButton.Down: selectedRow = (selectedRow + 1) % rows.Count; Refresh(); return true;
                    case PhoneButton.Select:
                    case PhoneButton.Right:
                        openAsset = rows[selectedRow].asset; selectedAction = 0; statusText.text = ""; Refresh(); return true;
                    default: return false;   // Back: home screen
                }
            }
            switch (button)
            {
                case PhoneButton.Up: selectedAction = (selectedAction - 1 + TradeCount) % TradeCount; Refresh(); return true;
                case PhoneButton.Down: selectedAction = (selectedAction + 1) % TradeCount; Refresh(); return true;
                case PhoneButton.Select: DoTrade(TradesFor(openAsset)[selectedAction]); return true;
                case PhoneButton.Back:
                case PhoneButton.Left: openAsset = null; Refresh(); return true;
                default: return true;
            }
        }

        /// <summary>Do the selected trade on the open asset (also used by tests).</summary>
        public void DoTradeAt(int index) { selectedAction = index; DoTrade(TradesFor(openAsset)[index]); }

        void DoTrade(Trade t)
        {
            var a = openAsset;
            long each = Portfolio.ShareCents(a, market);
            string result = null;
            switch (t.kind)
            {
                case TradeKind.BuyShares:
                case TradeKind.BuyMaxShares:
                {
                    long count = t.kind == TradeKind.BuyMaxShares ? portfolio.AffordableShares(a, market) : t.amount;
                    if (count > 0 && portfolio.BuyShares(a, market, count, out long cost))
                        result = $"Bought {Plural(count, a.ticker)} for {Wallet.Format(cost)}";
                    else { Fail($"Not enough cash: 1 share is {Wallet.Format(each)}"); return; }
                    break;
                }
                case TradeKind.SellShares:
                case TradeKind.SellAll when a.wholeShares:
                {
                    long count = t.kind == TradeKind.SellAll ? portfolio.WholeShares(a) : t.amount;
                    long sold = portfolio.SellShares(a, market, count, out long got);
                    if (sold > 0) result = $"Sold {Plural(sold, a.ticker)} for {Wallet.Format(got)}";
                    break;
                }
                case TradeKind.BuyAmount:
                case TradeKind.BuyAllCash:
                {
                    long spent = portfolio.BuyAmount(a, market, t.kind == TradeKind.BuyAllCash ? portfolio.Wallet.Cents : t.amount);
                    if (spent > 0) result = $"Bought {Wallet.Format(spent)} of {a.ticker}";
                    else { Fail("Not enough cash"); return; }
                    break;
                }
                default:   // SellAmount, or SellAll on crypto
                {
                    long got = portfolio.SellAmount(a, market, t.kind == TradeKind.SellAll ? long.MaxValue / 4 : t.amount);
                    if (got > 0) result = $"Sold {Wallet.Format(got)} of {a.ticker}";
                    break;
                }
            }
            if (result == null) { Fail("You don't own any " + a.ticker); return; }
            statusText.text = result;
            statusText.color = Market.Up;
            Refresh();
        }

        void Fail(string message)
        {
            statusText.text = message;
            statusText.color = Market.Down;
            Refresh();
        }

        static string Plural(long n, string ticker) => n == 1 ? "1 share of " + ticker : $"{n:N0} shares of {ticker}";

        void Refresh()
        {
            if (rows.Count == 0) return;
            listView.SetActive(openAsset == null);
            detailView.SetActive(openAsset != null);
            if (openAsset == null) RefreshList(); else RefreshDetail(openAsset);
        }

        void RefreshList()
        {
            float invested = portfolio.InvestedValue(market);
            cashText.text = Wallet.Format(portfolio.Wallet.Cents);
            summaryText.text = $"Invested {FormatDollars(invested)}   ·   Net worth {FormatDollars(portfolio.Wallet.Dollars + invested)}";
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                float c = market.Change1h(r.asset);
                float owned = portfolio.Value(r.asset, market);
                r.sub.text = owned > 0f ? "own " + FormatDollars(owned) : r.asset.displayName;
                r.price.text = Market.FormatPrice(market.Price(r.asset));
                r.change.text = Market.FormatChange(c);
                r.change.color = Market.ChangeColor(c);
                r.highlight.SetActive(i == selectedRow);
            }
        }

        void RefreshDetail(MarketAsset a)
        {
            titleText.text = $"{a.ticker}  <size=75%><color=#FFFFFFAA>{a.displayName}</color></size>";
            priceText.text = Market.FormatPrice(market.Price(a));
            float c1 = market.Change1h(a), c24 = market.Change24h(a);
            changeText.text = $"1h <color=#{ColorUtility.ToHtmlStringRGB(Market.ChangeColor(c1))}>{Market.FormatChange(c1)}</color>"
                            + $"    24h <color=#{ColorUtility.ToHtmlStringRGB(Market.ChangeColor(c24))}>{Market.FormatChange(c24)}</color>";

            // Chart: one bar per hour, scaled between the day's low and high, green if up on the hour before.
            var h = market.History(a);
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var p in h) { lo = Mathf.Min(lo, p); hi = Mathf.Max(hi, p); }
            float w = chart.rect.width / Market.HistoryHours;
            for (int i = 0; i < bars.Count; i++)
            {
                int k = i - (bars.Count - h.Count);
                var rt = bars[i].rectTransform;
                bars[i].enabled = k >= 0;
                if (k < 0) continue;
                float t = hi > lo ? (h[k] - lo) / (hi - lo) : 0.5f;
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = Vector2.zero;
                rt.anchoredPosition = new Vector2(i * w + 1f, 0f);
                rt.sizeDelta = new Vector2(Mathf.Max(1f, w - 2f), Mathf.Lerp(0.08f, 1f, t) * chart.rect.height);
                bars[i].color = Market.ChangeColor(k == 0 ? 0f : h[k] - h[k - 1]);
            }

            double shares = portfolio.Shares(a);
            long whole = portfolio.WholeShares(a);
            long each = Portfolio.ShareCents(a, market);
            if (shares <= 0d) ownedText.text = "You don't own any yet";
            else if (a.wholeShares) ownedText.text = $"You own {whole:N0} {(whole == 1 ? "share" : "shares")}  =  {FormatDollars(portfolio.Value(a, market))}";
            else ownedText.text = $"You own {Portfolio.FormatShares(shares)} {a.ticker}  =  {FormatDollars(portfolio.Value(a, market))}";
            detailCashText.text = "Cash " + Wallet.Format(portfolio.Wallet.Cents);

            var trades = TradesFor(a);
            long cash = portfolio.Wallet.Cents;
            for (int i = 0; i < actions.Count; i++)
            {
                var t = trades[i];
                bool possible;
                switch (t.kind)
                {
                    case TradeKind.BuyShares:
                        actions[i].label.text = $"Buy {t.amount} {(t.amount == 1 ? "share" : "shares")}  ({Wallet.Format(t.amount * each)})";
                        possible = cash >= t.amount * each; break;
                    case TradeKind.BuyMaxShares:
                        long max = portfolio.AffordableShares(a, market);
                        actions[i].label.text = max > 0 ? $"Buy max  ({max:N0} for {Wallet.Format(max * each)})" : "Buy max";
                        possible = max > 0; break;
                    case TradeKind.SellShares:
                        actions[i].label.text = $"Sell 1 share  ({Wallet.Format(each)})";
                        possible = whole > 0; break;
                    case TradeKind.BuyAmount:
                        actions[i].label.text = "Buy " + Wallet.Format(t.amount);
                        possible = cash > 0; break;
                    case TradeKind.BuyAllCash:
                        actions[i].label.text = "Buy with all cash";
                        possible = cash > 0; break;
                    case TradeKind.SellAmount:
                        actions[i].label.text = "Sell " + Wallet.Format(t.amount);
                        possible = shares > 0d; break;
                    default:
                        actions[i].label.text = a.wholeShares && whole > 0 ? $"Sell all  ({whole:N0} for {Wallet.Format(whole * each)})" : "Sell all";
                        possible = shares > 0d; break;
                }
                actions[i].highlight.SetActive(i == selectedAction);
                actions[i].label.color = possible ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            }
        }

        static string FormatDollars(float d) => "$" + d.ToString(d >= 1000f ? "N0" : "N2");
    }
}
