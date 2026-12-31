using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Podsumowanie na arenie, zaraz po walce: wynik, boss, czas, trafienia, ustawienia i trzy możliwości.</summary>
    internal class SummaryView
    {
        public static readonly Texts.T[] Choices = { Texts.T.Again, Texts.T.Other, Texts.T.Leave };

        private class Stat { public Text Value, Note; }

        public readonly CanvasGroup Group;
        private readonly Text word, name, record;
        private readonly Image portrait, leftPointer, rightPointer;
        private readonly Stat time, hits, scale;
        private readonly Text[] options;
        private int option;

        public bool Shown => Group.gameObject.activeSelf;
        public Texts.T Selected => Choices[option];

        public SummaryView(Transform parent)
        {
            Group = Ui.Screen(parent, "Podsumowanie", 0.78f);
            Transform t = Group.transform;
            Ui.Art_(t, Art.Top, new Vector2(0, 485), 1, 16);
            word = Ui.Label(t, 62, Ui.Silk, new Vector2(0, 408), new Vector2(1400, 80));
            portrait = Ui.Portrait(t, new Vector2(0, 205), new Vector2(760, 310));
            name = Ui.Label(t, 44, Ui.Silk, new Vector2(0, 10), new Vector2(1400, 60));
            Ui.Art_(t, Art.Spacer, new Vector2(0, -36), 0.8f);
            time = NewStat(t, -400, Art.Time, 0.48f);
            hits = NewStat(t, 0, Art.Mask, 0.5f);
            scale = NewStat(t, 400, Art.Hunt, 0.62f);
            record = Ui.Label(t, 32, Ui.Gold, new Vector2(0, -264), new Vector2(1400, 50));
            options = Choices.Select((c, i) => Ui.Label(t, 36, Ui.Silk, new Vector2(0, -322 - i * 54), new Vector2(700, 54))).ToArray();
            leftPointer = Ui.Art_(t, Art.Pointer, Vector2.zero, 0.55f, 20);
            rightPointer = Ui.Art_(t, Art.Pointer, Vector2.zero, 0.55f, 20);
            rightPointer.rectTransform.localScale = new Vector3(-1, 1, 1);
            Ui.Art_(t, Art.Bottom, new Vector2(0, -500), 0.8f, 16);
            Group.gameObject.SetActive(false);
        }

        private static Stat NewStat(Transform t, float x, string icon, float size)
        {
            Ui.Art_(t, icon, new Vector2(x, -118), size);
            return new Stat { Value = Ui.Label(t, 38, Ui.Silk, new Vector2(x, -178), new Vector2(400, 50)), Note = Ui.Label(t, 22, Ui.Dim, new Vector2(x, -217), new Vector2(400, 36)) };
        }

        public void Fill(Boss boss, Outcome outcome, float seconds, int hitCount, Beaten beaten)
        {
            bool won = outcome == Outcome.Won;
            Record best = Records.Of(boss).FirstOrDefault(r => r.Health == Rematch.UsedHealth && r.Damage == Rematch.UsedDamage);
            word.text = Texts.Of(won ? Texts.T.Won : Texts.T.Lost);
            word.color = won ? Ui.Gold : Ui.Dim;
            portrait.sprite = boss.Entry ? boss.Entry.EnemySprite : null;
            portrait.enabled = portrait.sprite;
            name.text = boss.Name;
            time.Value.text = Ui.Time_(seconds);
            time.Note.text = Texts.Of(Texts.T.Best) + "  " + Ui.OrDash(best?.Best ?? 0);
            hits.Value.text = Ui.HitText(hitCount);
            hits.Value.color = won && hitCount == 0 ? Ui.Gold : Ui.Silk;
            hits.Note.text = Texts.Of(Texts.T.Clean) + "  " + Ui.OrDash(best?.BestClean ?? 0);
            scale.Value.text = Rematch.UsedHealth + "%  x" + Rematch.UsedDamage;
            scale.Note.text = Texts.Of(Texts.T.Wins) + "  " + (best?.Wins ?? 0) + "/" + (best?.Tries ?? 0);
            time.Note.color = (beaten & Beaten.Time) != 0 ? Ui.Gold : Ui.Dim;
            hits.Note.color = (beaten & Beaten.Clean) != 0 ? Ui.Gold : Ui.Dim;
            string[] which = new[] { (Beaten.Time, Texts.T.Best), (Beaten.Clean, Texts.T.Clean) }.Where(x => (beaten & x.Item1) != 0).Select(x => Texts.Of(x.Item2)).ToArray();
            record.text = which.Length > 0 ? Texts.Of(Texts.T.Record) + ": " + string.Join(", ", which) : "";
            option = 0;
            DrawOptions();
        }

        public void Move(int by)
        {
            option = (option + by + options.Length) % options.Length;
            DrawOptions();
        }

        public int OptionUnder(Vector2 mouse) => System.Array.FindIndex(options, o => RectTransformUtility.RectangleContainsScreenPoint(o.rectTransform, mouse, null));
        public void Point(int at) { option = at; DrawOptions(); }

        private void DrawOptions()
        {
            for (int i = 0; i < options.Length; i++) options[i].text = Texts.Of(Choices[i]);
            Text on = options[option];
            float side = on.preferredWidth / 2 + 46;
            leftPointer.gameObject.SetActive(false); // włączenie od nowa puszcza animację wskaźnika
            rightPointer.gameObject.SetActive(false);
            leftPointer.rectTransform.anchoredPosition = on.rectTransform.anchoredPosition + new Vector2(-side, 0);
            rightPointer.rectTransform.anchoredPosition = on.rectTransform.anchoredPosition + new Vector2(side, 0);
            leftPointer.gameObject.SetActive(true);
            rightPointer.gameObject.SetActive(true);
        }
    }
}
