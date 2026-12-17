namespace CellClicker.Platform
{
    /// <summary>shop_opened: a shop popup opened.</summary>
    public class ShopOpenedEvent : Unity.Services.Analytics.Event
    {
        public ShopOpenedEvent() : base("shop_opened") { }

        public string Shop { set => SetParameter("shop", value); }
    }
}
