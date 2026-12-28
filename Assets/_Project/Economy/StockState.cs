namespace Cybertrap.Economy
{
    public sealed class StockState
    {
        public double Price { get; set; }

        public double EncryptedShare { get; set; }

        public int OriginSite { get; set; }

        public bool[] SitesHit { get; set; }

        public bool SpreadStopped { get; set; }

        public bool RansomNoteSeen { get; set; }

        public bool CrisisDeclared { get; set; }
    }
}
