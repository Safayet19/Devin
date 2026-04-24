using CyberStrike.Save;

namespace CyberStrike.Economy
{
    /// <summary>Thin wrapper so gameplay code never touches PlayerProgress directly.</summary>
    public static class CurrencyManager
    {
        public static int Coins => PlayerProgress.Coins;

        public static void AwardCoins(int amount) => PlayerProgress.AddCoins(amount);
        public static bool SpendCoins(int amount) => PlayerProgress.SpendCoins(amount);
    }
}
