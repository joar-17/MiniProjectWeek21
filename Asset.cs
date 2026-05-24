using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using NanoidDotNet;

namespace MiniProjectWeek21
{
    abstract class Asset
    {
        public string Brand {  get; set; }
        public string Model { get; set; }
        public DateTime PurchaseDate { get; set; }
        public Price PriceOfProduct { get; set; }
        public string Office { get; set; }
        public string AssetType { get; set; }
        public string Status { get; set; }
        public string Id { get; set; } = Nanoid.Generate(size: 4);
        public TimeSpan AssetAge { get; set; }

        public Asset()
        {
        }

        public Asset(Price priceOfProduct, DateTime purchaseDate, string brand, string model, string office)
        {
            PriceOfProduct = priceOfProduct;
            PurchaseDate = purchaseDate;
            Brand = brand;
            Model = model;
            Office = office;

            AssetAge = DateTime.Now - PurchaseDate;
            switch (AssetAge.Days)
            {
                case > 1005:
                    Status = "\u001b[31mRED\u001b[0m";
                    break;
                case > 915:
                    Status = "\u001b[33mYELLOW\u001b[0m";
                    break;
                default:
                    Status = " ";
                    break;
            }
        }

        public virtual void Display()
        {

        }
    }
}
