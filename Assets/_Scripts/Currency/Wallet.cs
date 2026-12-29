using System;
using UnityEngine;

// Two currencies (names are placeholders): Scribbles (soft) and Gold Stars (hard).
// LOCAL save for now. The design doc wants the server to own balances: when that exists,
// only the inside of this class needs to change.
public static class Wallet
{
    // ---- design doc values ----
    public const int StartingScribbles = 300;
    public const int WinPay = 20;
    public const int LossPay = 10;
    public const int DailyMatchCap = 300;       // wins + losses
    public const int FirstWinBonus = 40;        // on top of the cap
    public const int WeeklyWinsNeeded = 10;
    public const int WeeklyBonus = 150;
    public const int AdStarsPerDay = 3;
    public const int ResetHourUtc = 0;          // pick after the launch market is chosen

    [Serializable]
    class Data
    {
        public int scribbles = StartingScribbles;
        public int goldStars, adStarsToday;
        public int day, matchEarnedToday;
        public bool firstWinDone;
        public int week, weeklyWins;
        public bool weeklyClaimed;
    }

    public class MatchReward
    {
        public int match, firstWin, weekly;
        public bool capped;                     // daily cap reduced the match pay
        public int Total => match + firstWin + weekly;
    }

    public static event Action Changed;
    public static MatchReward LastReward { get; private set; }   // null = last match paid nothing

    static Data data;
    static string Key => "Wallet_" + PlayerProfile.PlayerId;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { data = null; Changed = null; LastReward = null; }

    static void Load()
    {
        if (data == null)
        {
            string json = PlayerPrefs.GetString(Key, "");
            data = string.IsNullOrEmpty(json) ? new Data() : JsonUtility.FromJson<Data>(json) ?? new Data();
            if (string.IsNullOrEmpty(json)) Save();
        }
        Roll();
    }

    // new day / new week (Monday). Only moves forward, so winding the clock back resets nothing.
    static void Roll()
    {
        int day = (DateTime.UtcNow.AddHours(-ResetHourUtc) - new DateTime(2024, 1, 1)).Days;   // a Monday
        if (day > data.day) { data.day = day; data.matchEarnedToday = 0; data.firstWinDone = false; data.adStarsToday = 0; }
        if (day / 7 > data.week) { data.week = day / 7; data.weeklyWins = 0; data.weeklyClaimed = false; }
    }

    static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    static void Commit() { Save(); Changed?.Invoke(); }

    public static int Scribbles { get { Load(); return data.scribbles; } }
    public static int GoldStars { get { Load(); return data.goldStars; } }
    public static int MatchEarnedToday { get { Load(); return data.matchEarnedToday; } }
    public static int WeeklyWins { get { Load(); return data.weeklyWins; } }

    // Call once per completed, eligible match.
    public static void GrantMatch(bool won)
    {
        Load();
        var r = new MatchReward();

        int basePay = won ? WinPay : LossPay;
        r.match = Mathf.Clamp(DailyMatchCap - data.matchEarnedToday, 0, basePay);
        r.capped = r.match < basePay;
        data.matchEarnedToday += r.match;

        if (won)
        {
            if (!data.firstWinDone) { data.firstWinDone = true; r.firstWin = FirstWinBonus; }

            data.weeklyWins++;
            if (!data.weeklyClaimed && data.weeklyWins >= WeeklyWinsNeeded)
            {
                data.weeklyClaimed = true;
                r.weekly = WeeklyBonus;
            }
        }

        data.scribbles += r.Total;
        LastReward = r;
        Commit();
    }

    public static void ClearLastReward() { LastReward = null; }

    // ---- rewarded ads ----
    public static int AdStarsToday { get { Load(); return data.adStarsToday; } }
    public static bool CanEarnAdStar => AdStarsToday < AdStarsPerDay;

    public static void GrantAdStar()
    {
        if (!CanEarnAdStar) return;
        data.adStarsToday++;
        data.goldStars++;
        Commit();
    }

    // ---- for later: shop ----
    public static void AddGoldStars(int amount)
    {
        if (amount <= 0) return;
        Load();
        data.goldStars += amount;
        Commit();
    }

    public static bool TrySpendScribbles(int cost)
    {
        Load();
        if (cost < 0 || data.scribbles < cost) return false;
        data.scribbles -= cost;
        Commit();
        return true;
    }

    public static bool TrySpendGoldStars(int cost)
    {
        Load();
        if (cost < 0 || data.goldStars < cost) return false;
        data.goldStars -= cost;
        Commit();
        return true;
    }
}