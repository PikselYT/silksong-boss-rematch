using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;
using TeamCherry.Localization;

namespace PikselytMod
{
    /// <summary>Napisy moda. Prototyp ma polski i angielski, przed wydaniem dochodzą pozostałe języki gry.</summary>
    internal static class Texts
    {
        internal enum T { Mod, Title, Keys, None, NoHit, Hits, Won, Lost, Left, List, ListInfo, Health, HealthInfo, Damage, DamageInfo }

        private static readonly Dictionary<string, string[]> all = new Dictionary<string, string[]>
        {
            ["pl"] = new[] { "Walki z bossami", "Powtórz walkę", "Strzałki: wybór     Enter: walcz     Esc: zamknij", "Nie ma jeszcze bossa do powtórzenia", "bez trafienia", "trafienia: {0}", "Wygrana", "Przegrana", "Walka przerwana",
                "Lista walk", "Na ławce otwiera listę pokonanych bossów, z którymi można walczyć ponownie.", "Zdrowie bossa", "Ile zdrowia ma boss w powtórce. Fazy walki przesuwają się razem z nim. Nie dotyczy końcowych bossów.", "Obrażenia bossa", "Ile masek zabiera cios bossa w powtórce. Nie dotyczy końcowych bossów." },
            ["en"] = new[] { "Boss Rematch", "Rematch", "Arrows: choose     Enter: fight     Esc: close", "No boss to rematch yet", "no hit", "hits taken: {0}", "Victory", "Defeat", "Fight abandoned",
                "Fight List", "At a bench, opens the list of beaten bosses you can fight again.", "Boss Health", "How much health a boss has in a rematch. Fight phases scale with it. Final bosses are not affected.", "Boss Damage", "How many masks a boss hit takes in a rematch. Final bosses are not affected." }
        };

        /// <summary>Spolszczenie podmienia angielską wersję gry, więc polski jest wtedy, gdy gra jest ustawiona na angielski, a spolszczenie włączone.</summary>
        private static string Current => Language.CurrentLanguage().ToString().ToLowerInvariant() == "en" && PolishOn() ? "pl" : "en";

        public static string Of(T text) => all[Current][(int)text];
        public static string Polish(T text) => all["pl"][(int)text];

        public static object[] Tags(T name, T info, string values) => all.SelectMany(l =>
        {
            string dot = l.Key == "pl" ? "" : "." + l.Key;
            var tags = new List<string> { "nazwa" + dot + "=" + l.Value[(int)name] };
            if (values != null) tags.Add("wartosci" + dot + "=" + values);
            if (dot != "") { tags.Add("opis" + dot + "=" + l.Value[(int)info]); tags.Add("mod" + dot + "=" + l.Value[(int)T.Mod]); }
            return tags;
        }).Cast<object>().ToArray();

        private static bool PolishOn() => Chainloader.PluginInfos.TryGetValue("pikselyt.silksong.pl", out var info) && (object)info.Instance != null
            && info.Instance.Config.TryGetEntry<bool>("Spolszczenie", "Wlaczone", out var on) && on.Value;
    }
}
