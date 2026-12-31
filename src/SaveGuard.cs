using System;
using HarmonyLib;

namespace PikselytMod
{
    /// <summary>
    /// Od wyruszenia na walkę do powrotu na ławkę nic nie trafia na dysk ani do osiągnięć.
    /// Gra dostaje odpowiedź „zapisano", bo czeka na nią przy śmierci i wyjściu do menu.
    /// </summary>
    internal static class SaveGuard
    {
        public static bool Blocked;

        public static void Install(Harmony harmony)
        {
            harmony.PatchAll(typeof(Save));
            harmony.PatchAll(typeof(SaveData));
            harmony.PatchAll(typeof(RestorePoint));
            foreach (string name in new[] { "AwardAchievementToPlayer", "UpdateAchievementProgress", "QueueAchievement", "QueueAchievementProgress" })
                harmony.Patch(AccessTools.Method(typeof(AchievementHandler), name) ?? throw new MissingMethodException("AchievementHandler." + name),
                    prefix: new HarmonyMethod(typeof(SaveGuard), nameof(NotDuringFight)));
        }

        private static bool NotDuringFight() => !Blocked;

        private static bool AllowOrSkip(Action<bool> callback)
        {
            if (!Blocked) return true;
            callback?.Invoke(true);
            return false;
        }

        [HarmonyPatch(typeof(GameManager), "SaveGame", new[] { typeof(int), typeof(Action<bool>), typeof(bool), typeof(AutoSaveName) })]
        private static class Save { private static bool Prefix(Action<bool> ogCallback) => AllowOrSkip(ogCallback); }

        [HarmonyPatch(typeof(GameManager), "SaveGameData")]
        private static class SaveData { private static bool Prefix(Action<bool> ogCallback) => AllowOrSkip(ogCallback); }

        [HarmonyPatch(typeof(GameManager), "DoSaveRestorePoint")]
        private static class RestorePoint { private static bool Prefix(Action<bool> callback) => AllowOrSkip(callback); }
    }
}
