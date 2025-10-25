using HarmonyLib;
using ItemStatsSystem;
using System.Collections.Generic;

namespace MoreLost
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        public const string Guid = "Reits.MoreLost";
        public void Awake()
        {
            new Harmony(Guid).PatchAll();
        }
    }
}
