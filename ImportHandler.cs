using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProjectWeek21
{
    internal class ImportHandler
    {
        List<Asset> assetList = new List<Asset>();

        public void AddAsset(Asset asset)
        {
            assetList.Add(asset);
        }

        public List<Asset> GetAssets()
        {
            return assetList;
        }
    }
}
