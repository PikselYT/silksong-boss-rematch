using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D;

namespace PikselytMod
{
    /// <summary>
    /// Ozdoby z samej gry. Bierze te, które gra ma już w pamięci, a resztę dobiera z jej plików.
    /// Paczkę zamyka od razu po odczycie, bo inaczej gra nie mogłaby jej potem otworzyć. Brak grafiki nie zatrzymuje moda.
    /// </summary>
    internal static class Art
    {
        public const string Time = "Score_Counter_Time0007", Mask = "Flea_Scoreboard_Icons_0004_Hornet", Hunt = "Kill_quest_icon", Web = "crest_glow_web", Dust = "UI_salt_splats_0002_1",
            Corner = "Inv_0014_selection_cursor", Spacer = "completed_quests_spacer";
        public static readonly string[] Top = Frames("Quest_Board_top_fleur", 7), Bottom = Frames("Quest_Board_bottom_fleur", 7), Pointer = Frames("main_menu_cursor_small", 11);

        private static readonly Dictionary<string, string[]> atlases = new Dictionary<string, string[]>
        {
            ["quest_ui"] = Top.Concat(Bottom).ToArray(),
            ["fleascoreboard"] = new[] { Time, Mask },
            ["crest_get"] = new[] { Web },
            ["hud_patch"] = new[] { Dust },
            ["inventory"] = new[] { Hunt, Corner, Spacer },
            ["menu cursors"] = Pointer
        };
        private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        public static Sprite Get(string name) => sprites.TryGetValue(name, out Sprite s) && s ? s : null;

        /// <summary>Wołać przed pokazaniem ekranu: gra mogła w międzyczasie zwolnić grafikę wziętą z jej pamięci.</summary>
        public static void Load()
        {
            string[] missing = Missing(atlases.Values.SelectMany(n => n));
            if (missing.Length == 0) return;
            foreach (Sprite s in Resources.FindObjectsOfTypeAll<Sprite>())
                if (Array.IndexOf(missing, s.name) >= 0 && s.texture) sprites[s.name] = s;
            foreach (var a in atlases)
            {
                string[] wanted = Missing(a.Value);
                if (wanted.Length == 0) continue;
                try { FromFile(a.Key, wanted); }
                catch (Exception e) { Log.Error("ozdoby „" + a.Key + "”: " + e.Message); }
            }
            missing = Missing(missing);
            if (missing.Length > 0) Log.Error("brakuje ozdób: " + string.Join(", ", missing));
        }

        private static string[] Missing(IEnumerable<string> names) => names.Where(n => { Sprite s = Get(n); return !s || !s.texture; }).ToArray();

        private static void FromFile(string atlas, string[] names)
        {
            AssetBundle open = AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(b => !b.isStreamedSceneAssetBundle && b.GetAllAssetNames().Any(n => n.Replace(" ", "").EndsWith("/" + atlas + ".spriteatlas", StringComparison.OrdinalIgnoreCase)));
            AssetBundle own = null;
            if (!open)
            {
                string file = Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "aa"), atlas + ".spriteatlas.bundle", SearchOption.AllDirectories).FirstOrDefault();
                if (file == null) return;
                open = own = AssetBundle.LoadFromFile(file);
                if (!open) return;
            }
            try
            {
                foreach (SpriteAtlas a in open.LoadAllAssets<SpriteAtlas>())
                    foreach (string n in names)
                    {
                        Sprite s = a.GetSprite(n);
                        if (s) sprites[n] = s;
                    }
            }
            finally { if (own) own.Unload(false); }
        }

        private static string[] Frames(string name, int count) => Enumerable.Range(0, count).Select(i => name + i.ToString("0000")).ToArray();
    }
}
