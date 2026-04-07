using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Registry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KitchenLib.Utils;
using UnityEngine;


namespace KitchenWaterJug.Registry
{
    public abstract class ModCard : CustomUnlockCard
    {

        public virtual IDictionary<Locale, UnlockInfo> LocalisedInfo { get; }

        public override LocalisationObject<UnlockInfo> Info
        {
            get
            {
                var info = new LocalisationObject<UnlockInfo>();

                foreach (var entry in LocalisedInfo)
                {
                    info.Add(entry.Key, entry.Value);
                }

                return info;
            }
        }
    }
}