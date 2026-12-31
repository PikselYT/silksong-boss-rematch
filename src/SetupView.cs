using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Ustawienia wybranej walki, w miejscu opisu bossa. Wskaźnik zaczyna na „Walcz”, a modyfikatory są nad nim.</summary>
    internal class SetupView
    {
        private const float FightY = -216, RowsY = -172, RowHeight = 30;

        public readonly GameObject Root;
        private readonly Dictionary<Texts.T, Text> rows;
        private readonly Image leftPointer, rightPointer;
        private List<Texts.T> order = new List<Texts.T>();

        public bool On { get; private set; }
        /// <summary>Zaznaczony wiersz: rodzaj walki, zdrowie, obrażenia albo „Walcz”.</summary>
        public Texts.T Selected { get; private set; }

        public SetupView(Transform parent, float x)
        {
            Root = new GameObject("Ustawienia walki", typeof(RectTransform));
            Root.transform.SetParent(parent, false);
            rows = new[] { Texts.T.Kind, Texts.T.Health, Texts.T.Damage, Texts.T.Fight }.ToDictionary(r => r,
                r => Ui.Label(Root.transform, r == Texts.T.Fight ? 36 : 26, Ui.Silk, new Vector2(x, FightY), new Vector2(760, r == Texts.T.Fight ? 44 : RowHeight)));
            leftPointer = Ui.Art_(Root.transform, Art.Pointer, Vector2.zero, 0.45f, 20);
            rightPointer = Ui.Art_(Root.transform, Art.Pointer, Vector2.zero, 0.45f, 20);
            rightPointer.rectTransform.localScale = new Vector3(-1, 1, 1);
            Root.SetActive(false);
        }

        public void Show(bool on)
        {
            On = on;
            Selected = Texts.T.Fight;
        }

        public void Move(int by) => Selected = order[Mathf.Clamp(order.IndexOf(Selected) + by, 0, order.Count - 1)];
        public void Point(Texts.T row) => Selected = row;

        /// <summary>Końcowych bossów nie skalujemy, a w walce bez trafienia dodatkowe obrażenia nic nie zmieniają, więc tych wierszy wtedy nie ma.</summary>
        public void Draw(Boss boss, int health, int damage)
        {
            Root.SetActive(On && boss != null);
            if (!Root.activeSelf) return;
            order = new List<Texts.T> { Texts.T.Kind };
            if (!boss.Final) order.Add(Texts.T.Health);
            if (!boss.Final && !Panel.NoHit) order.Add(Texts.T.Damage);
            order.Add(Texts.T.Fight);
            if (!order.Contains(Selected)) Selected = Texts.T.Fight;

            foreach (var r in rows) r.Value.gameObject.SetActive(order.Contains(r.Key));
            for (int i = 0; i < order.Count - 1; i++) rows[order[i]].rectTransform.anchoredPosition = new Vector2(rows[order[i]].rectTransform.anchoredPosition.x, RowsY + (order.Count - 2 - i) * RowHeight);
            Fill(Texts.T.Kind, Texts.Of(Panel.NoHit ? Texts.T.Clean : Texts.T.Normal));
            Fill(Texts.T.Health, health + "%");
            Fill(Texts.T.Damage, "+" + damage);
            rows[Texts.T.Fight].text = Texts.Of(Texts.T.Fight);
            rows[Texts.T.Fight].color = Selected == Texts.T.Fight ? Ui.Gold : Ui.Dim;
            Pointers(rows[Selected]);
        }

        private void Fill(Texts.T row, string value)
        {
            bool on = row == Selected;
            rows[row].color = on ? Ui.Silk : Ui.Dim;
            rows[row].text = Texts.Of(row) + "     " + (on ? "<color=#FFCC59><   " + value + "   ></color>" : value);
        }

        private void Pointers(Text on)
        {
            float side = on.preferredWidth / 2 + 40;
            foreach (Image p in new[] { leftPointer, rightPointer })
            {
                p.gameObject.SetActive(false); // włączenie od nowa puszcza animację wskaźnika
                p.rectTransform.anchoredPosition = on.rectTransform.anchoredPosition + new Vector2(p == leftPointer ? -side : side, 0);
                p.gameObject.SetActive(true);
            }
        }

        /// <summary>Wiersz pod kursorem myszy albo null.</summary>
        public Texts.T? RowUnder(Vector2 mouse)
        {
            if (!On) return null;
            foreach (Texts.T r in order) if (RectTransformUtility.RectangleContainsScreenPoint(rows[r].rectTransform, mouse, null)) return r;
            return null;
        }
    }
}
