using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProjectWeek21
{
    internal class Smartphone : Asset
    {
        public Smartphone() : base()
        {

        }

        public Smartphone(Price priceOfProduct, DateTime purchaseDate, string brand, string model, string office) : base(priceOfProduct, purchaseDate, brand, model, office)
        {
            AssetType = "Mobile Phone";
        }

        public override void Display()
        {
            string currencySymbol;
            double localPrice = PriceOfProduct.Cost * PriceOfProduct.ConversionRate;

            if (PriceOfProduct.ConversionRate == Currency.USD)
            {
                currencySymbol = Currency.DollarSymbol;
            }
            else if (PriceOfProduct.ConversionRate == Currency.SEK)
            {
                currencySymbol = Currency.KronorSymbol;
            }
            else if (PriceOfProduct.ConversionRate == Currency.EUR)
            {
                currencySymbol = Currency.EuroSymbol;
            }
            else
            {
                currencySymbol = "";
            }

            Console.WriteLine($" {Id.PadRight(6)} | {Office.PadRight(10)} | {AssetType.PadRight(13)} | {Brand.PadRight(10)} | {Model.PadRight(12)} | {PriceOfProduct.Cost.ToString().PadRight(9)} | {Math.Round(localPrice).ToString().PadRight(7)} {currencySymbol.PadRight(3)} | {PurchaseDate.ToString("yyyy-MM-dd").PadRight(13)} | {AssetAge.Days.ToString().PadRight(5)} days | {Status} ");
        }
    }
}
