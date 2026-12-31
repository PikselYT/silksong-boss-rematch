using System;
using System.Reflection;

namespace PikselytMod
{
    /// <summary>
    /// Stan postępu sprzed walki, w tej samej postaci, w jakiej gra zapisuje go na dysk.
    /// Przywracanie wpisuje wartości do istniejących obiektów, bo reszta gry trzyma do nich odnośniki.
    /// </summary>
    internal class Snapshot
    {
        private readonly string json;
        private readonly int silk = PlayerData.instance.silk, silkParts = PlayerData.instance.silkParts;

        private Snapshot(string json) { this.json = json; }

        public static Snapshot Take() =>
            new Snapshot(SaveDataUtility.SerializeSaveData(new SaveGameData(PlayerData.instance, SceneData.instance)));

        public void Restore()
        {
            SaveGameData old = SaveDataUtility.DeserializeSaveData<SaveGameData>(json);
            old.playerData.ResetNonSerializableFields();
            old.playerData.SetupExistingPlayerData();
            Copy(old.playerData, PlayerData.instance);
            Copy(old.sceneData, SceneData.instance);
            QuestManager.IncrementVersion();
            CollectableItemManager.IncrementVersion();
        }

        /// <summary>Odrodzenie samo dolewa jedwabiu, więc na końcu wraca dokładnie tyle, ile było.</summary>
        public void RestoreSilk()
        {
            PlayerData.instance.silk = silk;
            PlayerData.instance.silkParts = silkParts;
            SilkSpool spool = GameCameras.instance ? GameCameras.instance.silkSpool : null;
            if (spool) spool.RefreshSilk();
        }

        private static void Copy(object from, object to)
        {
            for (Type t = to.GetType(); t != null && t != typeof(object); t = t.BaseType)
                foreach (FieldInfo f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (!f.IsInitOnly) f.SetValue(to, f.GetValue(from));
        }
    }
}
