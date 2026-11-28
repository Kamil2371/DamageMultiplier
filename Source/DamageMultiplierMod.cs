using System;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Hooks;
using BTD_Mod_Helper.Api.Hooks.BloonHooks;
using Il2CppAssets.Scripts.Simulation.Bloons;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppAssets.Scripts.Simulation.Towers.Projectiles;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(
    typeof(DamageMultiplier.DamageMultiplierMod),
    DamageMultiplier.ModHelperData.Name,
    DamageMultiplier.ModHelperData.Version,
    DamageMultiplier.ModHelperData.RepoOwner)]

[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace DamageMultiplier
{
    public class DamageMultiplierMod : BloonsTD6Mod
    {
        public static int Multiplier { get; private set; } = 1;

        public override void OnApplicationStart()
        {
            MelonLogger.Msg("Damage Multiplier loaded.");
        }

        public override void OnUpdate()
        {
            base.OnUpdate();

            if (!Input.GetKeyDown(KeyCode.RightControl))
                return;

            if (InGame.instance == null)
                return;

            PopupScreen.instance.ShowSetValuePopup(
                "MNOZNIK OBRAZEN",
                "Wpisz wartosc od 1 do 999999.",
                new Action<int>(SetMultiplier),
                Multiplier);
        }

        private static void SetMultiplier(int value)
        {
            Multiplier = Math.Clamp(value, 1, 999999);
            MelonLogger.Msg("Damage multiplier set to " + Multiplier);
        }

        public override void OnGameObjectsReset()
        {
            Multiplier = 1;
        }
    }

    public static class DamageMultiplierHook
    {
        [HookTarget(typeof(BloonDamageHook), HookTargetAttribute.EHookType.Prefix)]
        public static bool ModifyDamage(
            ref Bloon @this,
            ref float totalAmount,
            ref Projectile projectile,
            ref bool distributeToChildren,
            ref bool overrideDistributeBlocker,
            ref bool createEffect,
            ref Tower tower,
            ref Il2Cpp.BloonProperties immuneBloonProperties,
            ref Il2Cpp.BloonProperties originalImmuneBloonProperties,
            ref bool canDestroyProjectile,
            ref bool ignoreNonTargetable,
            ref bool blockSpawnChildren,
            ref bool ignoreInvunerable,
            ref HookNullable<int> powerActivatedByPlayerId)
        {
            if (DamageMultiplierMod.Multiplier > 1 && totalAmount > 0)
            {
                float original = totalAmount;
                totalAmount *= DamageMultiplierMod.Multiplier;

                MelonLogger.Msg(
                    "Damage changed: " + original +
                    " -> " + totalAmount +
                    " (x" + DamageMultiplierMod.Multiplier + ")");
            }

            return true;
        }
    }
}
