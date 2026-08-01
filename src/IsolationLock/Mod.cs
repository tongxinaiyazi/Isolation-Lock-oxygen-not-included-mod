using HarmonyLib;
using KMod;
using UnityEngine;

namespace IsolationLockMod
{
    public sealed class Mod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            IsolationLockRegistry.Reset();
            Debug.Log("[IsolationLock] 0.1.0 loaded");
        }
    }
}
