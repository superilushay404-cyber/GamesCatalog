namespace GamesCatalog
{
    internal class PurchaseInfo
    {
        public PurchaseInfo(string game, float totalSpend, float balanceBeforePurchase, float balanceAfterPurchase)
        {
            GameName = game;
            TotalSpend = totalSpend;
            BalanceBeforePurchase = balanceBeforePurchase;
            BalanceAfterPurchase = balanceAfterPurchase;
        }

        public string GameName { get; set; }

        public float TotalSpend { get; set; }

        public float BalanceBeforePurchase { get; set; }

        public float BalanceAfterPurchase { get; set; }
    }
}
