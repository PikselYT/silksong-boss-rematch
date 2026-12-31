using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PikselytMod
{
    /// <summary>Wyniki jednej walki przy jednym ustawieniu zdrowia i obrażeń.</summary>
    internal class Record
    {
        public int Health, Damage, Tries, Wins;
        /// <summary>Najlepszy czas wygranej i najlepszy czas wygranej bez trafienia. Zero: jeszcze nie ma.</summary>
        public float Best, BestClean;
    }

    /// <summary>Który z dwóch rekordów padł w tej walce. Przy pierwszej wygranej bez trafienia padają oba.</summary>
    [Flags]
    internal enum Beaten { None = 0, Time = 1, Clean = 2 }

    /// <summary>
    /// Rekordy leżą w osobnym pliku obok ustawień modów, nigdy w zapisie gry. Osobne dla każdego miejsca zapisu.
    /// Wiersz: miejsce zapisu, walka (Boss.Key), zdrowie, obrażenia, próby, wygrane, czas, czas bez trafienia.
    /// </summary>
    internal static class Records
    {
        private static readonly string file = Path.Combine(BepInEx.Paths.ConfigPath, ModInfo.Id + ".rekordy.txt");
        private static Dictionary<string, Record> all;

        /// <summary>Wyniki bossa przy wszystkich ustawieniach, od najłatwiejszego.</summary>
        public static Record[] Of(Boss boss)
        {
            Load();
            string start = Slot + "\t" + boss.Key + "\t";
            return all.Where(p => p.Key.StartsWith(start, StringComparison.Ordinal)).Select(p => p.Value).OrderBy(r => r.Health * r.Damage).ThenBy(r => r.Health).ToArray();
        }

        /// <summary>Dopisuje walkę. Zwraca, które rekordy tego ustawienia padły.</summary>
        public static Beaten Add(Boss boss, int health, int damage, Outcome outcome, float seconds, int hits)
        {
            Load();
            string key = string.Join("\t", new[] { Slot, boss.Key, health.ToString(), damage.ToString() });
            if (!all.TryGetValue(key, out Record r)) all[key] = r = new Record { Health = health, Damage = damage };
            r.Tries++;
            Beaten beaten = Beaten.None;
            if (outcome == Outcome.Won)
            {
                r.Wins++;
                if (r.Best == 0 || seconds < r.Best) { r.Best = seconds; beaten |= Beaten.Time; }
                if (hits == 0 && (r.BestClean == 0 || seconds < r.BestClean)) { r.BestClean = seconds; beaten |= Beaten.Clean; }
            }
            Save();
            return beaten;
        }

        private static string Slot => GameManager.instance.profileID.ToString();

        private static void Load()
        {
            if (all != null) return;
            var read = new Dictionary<string, Record>();
            if (File.Exists(file))
                foreach (string line in File.ReadAllLines(file))
                {
                    string[] c = line.Split('\t');
                    if (c.Length == 8 && int.TryParse(c[2], out int health) && int.TryParse(c[3], out int damage) && int.TryParse(c[4], out int tries)
                        && int.TryParse(c[5], out int wins) && Number(c[6], out float best) && Number(c[7], out float clean))
                        read[string.Join("\t", c.Take(4).ToArray())] = new Record { Health = health, Damage = damage, Tries = tries, Wins = wins, Best = best, BestClean = clean };
                    else Log.Error("rekordy: pomijam nieczytelny wiersz „" + line + "”");
                }
            all = read;
        }

        /// <summary>Najpierw plik obok, potem podmiana, żeby przerwany zapis nie zostawił połowy rekordów.</summary>
        private static void Save()
        {
            try
            {
                File.WriteAllLines(file + ".nowy", all.Select(p => string.Join("\t", new[] { p.Key, p.Value.Tries.ToString(), p.Value.Wins.ToString(), Text(p.Value.Best), Text(p.Value.BestClean) })).ToArray());
                if (File.Exists(file)) File.Delete(file);
                File.Move(file + ".nowy", file);
            }
            catch (IOException e) { Log.Error("rekordów nie udało się zapisać: " + e.Message); }
        }

        private static string Text(float f) => f.ToString("0.000", CultureInfo.InvariantCulture);
        private static bool Number(string s, out float f) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f);
    }
}
