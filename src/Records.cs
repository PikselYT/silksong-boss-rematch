using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PikselytMod
{
    /// <summary>Wyniki jednej walki: osobno dla rodzaju walki i dla każdego ustawienia zdrowia i obrażeń.</summary>
    internal class Record
    {
        public bool NoHit;
        public int Health, Damage, Tries, Wins;
        /// <summary>Najszybsza wygrana. Zero: jeszcze nie ma.</summary>
        public float Best;
    }

    /// <summary>
    /// Rekordy leżą w osobnym pliku obok ustawień modów, nigdy w zapisie gry. Osobne dla każdego miejsca zapisu.
    /// Wiersz: miejsce zapisu, walka (Boss.Key), rodzaj walki, zdrowie, dodatkowe obrażenia, próby, wygrane, czas.
    /// </summary>
    internal static class Records
    {
        private static readonly string file = Path.Combine(BepInEx.Paths.ConfigPath, ModInfo.Id + ".rekordy.txt");
        private const string Normal = "zwykla", Clean = "bez-trafienia";
        private static Dictionary<string, Record> all;

        /// <summary>Wynik przy tym ustawieniu albo null, gdy nikt jeszcze tak nie walczył.</summary>
        public static Record Of(Boss boss, bool noHit, int health, int damage)
        {
            Load();
            all.TryGetValue(KeyOf(boss, noHit, health, damage), out Record r);
            return r;
        }

        private static string KeyOf(Boss boss, bool noHit, int health, int damage) =>
            string.Join("\t", new[] { Slot, boss.Key, noHit ? Clean : Normal, health.ToString(), damage.ToString() });

        /// <summary>Dopisuje walkę. Zwraca, czy padł rekord tego ustawienia.</summary>
        public static bool Add(Boss boss, bool noHit, int health, int damage, Outcome outcome, float seconds)
        {
            Load();
            string key = KeyOf(boss, noHit, health, damage);
            if (!all.TryGetValue(key, out Record r)) all[key] = r = new Record { NoHit = noHit, Health = health, Damage = damage };
            r.Tries++;
            if (outcome == Outcome.Won) r.Wins++;
            bool record = outcome == Outcome.Won && (r.Best == 0 || seconds < r.Best);
            if (record) r.Best = seconds;
            Save();
            return record;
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
                    if (c.Length == 8 && (c[2] == Normal || c[2] == Clean) && int.TryParse(c[3], out int health) && int.TryParse(c[4], out int damage) && int.TryParse(c[5], out int tries)
                        && int.TryParse(c[6], out int wins) && Number(c[7], out float best))
                        read[string.Join("\t", c.Take(5).ToArray())] = new Record { NoHit = c[2] == Clean, Health = health, Damage = damage, Tries = tries, Wins = wins, Best = best };
                    else Log.Error("rekordy: pomijam nieczytelny wiersz „" + line + "”");
                }
            all = read;
        }

        /// <summary>Najpierw plik obok, potem podmiana, żeby przerwany zapis nie zostawił połowy rekordów.</summary>
        private static void Save()
        {
            try
            {
                File.WriteAllLines(file + ".nowy", all.Select(p => string.Join("\t", new[] { p.Key, p.Value.Tries.ToString(), p.Value.Wins.ToString(), Text(p.Value.Best) })).ToArray());
                if (File.Exists(file)) File.Delete(file);
                File.Move(file + ".nowy", file);
            }
            catch (IOException e) { Log.Error("rekordów nie udało się zapisać: " + e.Message); }
        }

        private static string Text(float f) => f.ToString("0.000", CultureInfo.InvariantCulture);
        private static bool Number(string s, out float f) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f);
    }
}
