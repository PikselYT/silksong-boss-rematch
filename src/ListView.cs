using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Wybór walki: po lewej ikony z dziennika łowcy, po prawej boss, jego opis i wyniki.</summary>
    internal class ListView
    {
        private static readonly int[] Healths = System.Enum.GetValues(typeof(BossHealth)).Cast<int>().ToArray(),
            Damages = System.Enum.GetValues(typeof(BossDamage)).Cast<int>().ToArray();
        private const float Left = -500, Right = 430;
        /// <summary>Okno siatki, miejsce na narożniki zaznaczenia przy jego brzegach i pas, w którym ikony gasną.</summary>
        private const float ViewWidth = 864, ViewHeight = 770, ViewY = -12, Edge = 48, BarX = -58;
        private const int Fading = 40;
        private static readonly Color Faded = new Color(0.5f, 0.5f, 0.52f), Disc = new Color(0.07f, 0.07f, 0.1f), Rim = new Color(0.75f, 0.76f, 0.82f, 0.45f);

        private class Avatar { public RectTransform Box; public Image Icon, Rim; }

        public readonly CanvasGroup Group;
        public readonly SetupView Setup;
        private readonly CanvasGroup cursorGroup;
        private readonly RectTransform view, grid, cursor;
        private readonly RectMask2D mask;
        private readonly Image track, thumb;
        private readonly Text title, none, keys, name, about, scale, legend, noRecords;
        private readonly Text[] columns, kinds;
        private readonly Image underline;
        private readonly Image portrait;
        private readonly Sprite ring = Ui.Circle(121, 3.5f), disc = Ui.Circle(0, 124);
        private readonly List<Avatar> avatars = new List<Avatar>();
        private int wide = 6;
        private float cell;
        private Vector2 cursorAt;
        private float scrollAt, scrollMax;

        public bool Shown => Group.gameObject.activeSelf;
        public int Columns => wide;

        public ListView(Transform parent)
        {
            Group = Ui.Screen(parent, "Lista", 0.9f);
            Transform t = Group.transform;
            Ui.Art_(t, Art.Top, new Vector2(0, 482), 1, 16);
            title = Ui.Label(t, 50, Ui.Silk, new Vector2(0, 415), new Vector2(1500, 70));

            grid = new GameObject("Ikony", typeof(RectTransform)).GetComponent<RectTransform>();
            view = new GameObject("Okno", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
            view.SetParent(t, false);
            view.anchoredPosition = new Vector2(Left, ViewY);
            view.sizeDelta = new Vector2(ViewWidth, ViewHeight);
            mask = view.GetComponent<RectMask2D>();
            grid.SetParent(view, false);
            track = Ui.Picture(t, new Color(0.75f, 0.76f, 0.82f, 0.22f));
            track.rectTransform.anchoredPosition = new Vector2(BarX, ViewY);
            track.rectTransform.sizeDelta = new Vector2(2, ViewHeight - 2 * Edge);
            thumb = Ui.Picture(t, Ui.Silk);
            cursor = new GameObject("Zaznaczenie", typeof(RectTransform)).GetComponent<RectTransform>();
            cursor.SetParent(grid, false);
            cursorGroup = cursor.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < 4; i++)
            {
                Image c = Ui.Art_(cursor, Art.Corner, Vector2.zero, 0.62f);
                c.rectTransform.anchorMin = c.rectTransform.anchorMax = new Vector2(i == 1 || i == 2 ? 1 : 0, i < 2 ? 1 : 0);
                c.rectTransform.localEulerAngles = new Vector3(0, 0, -90 * i);
            }
            none = Ui.Label(t, 32, Ui.Dim, new Vector2(Left, -30), new Vector2(720, 120));

            portrait = Ui.Portrait(t, new Vector2(Right, 162), new Vector2(700, 300));
            kinds = new[] { -180f, 180f }.Select(x => Ui.Label(t, 30, Ui.Silk, new Vector2(Right + x, 352), new Vector2(340, 50))).ToArray();
            underline = Ui.Picture(t, Ui.Gold);
            name = Ui.Label(t, 46, Ui.Silk, new Vector2(Right, -28), new Vector2(860, 60));
            Ui.Art_(t, Art.Spacer, new Vector2(Right, -68), 0.8f);
            about = Ui.Label(t, 23, Ui.Dim, new Vector2(Right, -134), new Vector2(860, 96), TextAnchor.UpperCenter);
            about.horizontalOverflow = HorizontalWrapMode.Wrap;
            scale = Ui.Label(t, 26, Ui.Silk, new Vector2(Right, -210), new Vector2(860, 40));
            Setup = new SetupView(t, Right);
            noRecords = Ui.Label(t, 26, Ui.Dim, new Vector2(Right, -290), new Vector2(860, 40));
            legend = Ui.Label(t, 22, Ui.Dim, new Vector2(Right, -250), new Vector2(860, 34));
            columns = new[] { 90f, 270f, 440f, 610f, 780f }.Select(x => Ui.Label(t, 24, Ui.Silk, new Vector2(x, -358), new Vector2(166, 176), TextAnchor.UpperCenter)).ToArray();
            Ui.Art_(t, Art.Bottom, new Vector2(0, -452), 0.8f, 16);
            keys = Ui.Label(t, 22, Ui.Dim, new Vector2(0, -508), new Vector2(1500, 40));
            Group.gameObject.SetActive(false);
        }

        /// <summary>Im mniej bossów, tym większe ikony, żeby lista nigdy nie wyglądała na pustą.</summary>
        private void Layout(int count)
        {
            wide = count <= 6 ? 3 : count <= 12 ? 4 : 6;
            cell = wide == 3 ? 230 : wide == 4 ? 185 : 134;
            while (avatars.Count < count) avatars.Add(NewAvatar());
            int rows = (count + wide - 1) / wide, across = Mathf.Min(count, wide);
            for (int i = 0; i < avatars.Count; i++)
            {
                avatars[i].Box.gameObject.SetActive(i < count);
                avatars[i].Box.anchoredPosition = new Vector2((i % wide - (across - 1) / 2f) * cell, ((rows - 1) / 2f - i / wide) * cell);
                avatars[i].Box.sizeDelta = Vector2.one * (cell - 22);
            }
            scrollMax = Mathf.Max(0, (rows * cell + 2 * Edge - ViewHeight) / 2);
            mask.softness = new Vector2Int(0, scrollMax > 0 ? Fading : 0);
            track.enabled = thumb.enabled = scrollMax > 0;
            float bar = track.rectTransform.sizeDelta.y;
            thumb.rectTransform.sizeDelta = new Vector2(6, bar * ViewHeight / (ViewHeight + 2 * scrollMax));
            ScrollTo(scrollAt);
        }

        private Avatar NewAvatar()
        {
            var box = new GameObject("Ikona", typeof(RectTransform)).GetComponent<RectTransform>();
            box.SetParent(grid, false);
            Image back = Ui.Picture(box, Disc);
            back.sprite = disc;
            back.gameObject.AddComponent<Mask>();
            Ui.Stretch(back.rectTransform);
            var a = new Avatar { Box = box, Icon = Ui.Picture(back.transform, Color.white), Rim = Ui.Picture(box, Rim) };
            a.Icon.useSpriteMesh = true;
            a.Icon.preserveAspect = true;
            Ui.Stretch(a.Icon.rectTransform);
            a.Rim.sprite = ring;
            Ui.Stretch(a.Rim.rectTransform);
            return a;
        }

        public void Draw(List<Boss> bosses, int selected)
        {
            title.text = Texts.Of(Texts.T.Mod);
            keys.text = Texts.Of(Setup.On ? Texts.T.SetupKeys : Texts.T.Keys);
            cursorGroup.alpha = Setup.On ? 0.35f : 1;
            none.text = bosses.Count == 0 ? Texts.Of(Texts.T.None) : "";
            Layout(bosses.Count);
            for (int i = 0; i < bosses.Count; i++)
            {
                Sprite icon = bosses[i].Entry ? bosses[i].Entry.IconSprite : null;
                avatars[i].Icon.sprite = icon;
                avatars[i].Icon.enabled = icon;
                avatars[i].Icon.color = i == selected ? Color.white : Faded;
                avatars[i].Rim.color = i == selected ? Ui.Silk : Rim;
            }
            cursor.gameObject.SetActive(bosses.Count > 0);
            cursor.SetAsLastSibling();
            if (bosses.Count > 0) cursorAt = avatars[selected].Box.anchoredPosition;
            if (bosses.Count > 0) ShowRow(cursorAt.y);

            Boss boss = bosses.Count > 0 ? bosses[selected] : null;
            portrait.sprite = boss != null && boss.Entry ? boss.Entry.EnemySprite : null;
            portrait.enabled = portrait.sprite;
            name.text = boss != null ? boss.Name : "";
            about.text = !Setup.On && boss != null && boss.Entry ? boss.Entry.Description.ToString() : "";
            DrawKinds(boss != null && !Setup.On);
            if (boss != null) Setup.Draw(boss, HealthOf(boss), DamageOf(boss)); else Setup.Root.SetActive(false);
            Record now = boss == null ? null : Records.Of(boss, Panel.NoHit, HealthOf(boss), DamageOf(boss));
            scale.text = boss == null || Setup.On ? "" : Texts.Of(Texts.T.Health) + " " + HealthOf(boss) + "%"
                + (Panel.NoHit ? "" : "     " + Texts.Of(Texts.T.Damage) + " +" + DamageOf(boss))
                + (now == null ? "" : "     " + Texts.Of(Texts.T.Wins) + " " + now.Wins + "/" + now.Tries);
            DrawRecords(boss);
        }

        /// <summary>Przesuwa siatkę tylko tyle, żeby cały rząd zaznaczonego bossa był widoczny.</summary>
        private void ShowRow(float y)
        {
            float room = ViewHeight / 2 - Edge - cell / 2;
            ScrollTo(Mathf.Clamp(scrollAt, -room - y, room - y));
        }

        private void ScrollTo(float to) => scrollAt = Mathf.Clamp(to, -scrollMax, scrollMax);

        /// <summary>Kółko myszy: przewija o rzędy i nie zmienia zaznaczenia.</summary>
        public void Scroll(int rows) => ScrollTo(scrollAt + rows * cell);

        /// <summary>Czy kursor jest na pasku przewijania.</summary>
        public bool OnBar(Vector2 mouse) => scrollMax > 0 && RectTransformUtility.ScreenPointToLocalPointInRectangle(track.rectTransform, mouse, null, out Vector2 at)
            && Mathf.Abs(at.x) < 16 && Mathf.Abs(at.y) < ViewHeight / 2;

        public void DragBar(Vector2 mouse)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(track.rectTransform, mouse, null, out Vector2 at)) return;
            float way = (track.rectTransform.sizeDelta.y - thumb.rectTransform.sizeDelta.y) / 2;
            ScrollTo(-at.y / way * scrollMax);
        }

        /// <summary>Narożniki przeskakują na nową ikonę i lekko pulsują, jak w ekwipunku gry.</summary>
        public void Animate(bool jump)
        {
            float t = jump ? 1 : 1 - Mathf.Exp(-22 * Time.unscaledDeltaTime);
            cursor.anchoredPosition = Vector2.Lerp(cursor.anchoredPosition, cursorAt, t);
            grid.anchoredPosition = new Vector2(0, Mathf.Lerp(grid.anchoredPosition.y, scrollAt, t));
            float way = (track.rectTransform.sizeDelta.y - thumb.rectTransform.sizeDelta.y) / 2;
            thumb.rectTransform.anchoredPosition = new Vector2(BarX, ViewY - (scrollMax > 0 ? grid.anchoredPosition.y / scrollMax * way : 0));
            cursor.sizeDelta = Vector2.one * (cell - 26 + 5 * Mathf.Sin(Time.unscaledTime * 4));
        }

        /// <summary>Wybrany rodzaj walki świeci i ma podkreślenie.</summary>
        private void DrawKinds(bool on)
        {
            kinds[0].text = on ? Texts.Of(Texts.T.Normal) : "";
            kinds[1].text = on ? Texts.Of(Texts.T.Clean) : "";
            Text chosen = kinds[Panel.NoHit ? 1 : 0];
            foreach (Text k in kinds) k.color = k == chosen ? Ui.Gold : Ui.Dim;
            underline.enabled = on;
            underline.rectTransform.anchoredPosition = chosen.rectTransform.anchoredPosition + new Vector2(0, -25);
            underline.rectTransform.sizeDelta = new Vector2(chosen.preferredWidth, 2);
        }

        /// <summary>0: zwykła walka, 1: bez trafienia, -1: kursor jest gdzie indziej.</summary>
        public int KindUnder(Vector2 mouse) => System.Array.FindIndex(kinds, k => k.text != "" && RectTransformUtility.RectangleContainsScreenPoint(k.rectTransform, mouse, null));

        public int IconUnder(Vector2 mouse) => !RectTransformUtility.RectangleContainsScreenPoint(view, mouse, null) ? -1 : avatars.FindIndex(a => a.Box.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(a.Box, mouse, null));

        /// <summary>
        /// Najszybsze wygrane w wybranym rodzaju walki, wszystkie ustawienia naraz: w prawo zdrowie, w dół dodatkowe obrażenia.
        /// Walka bez trafienia ma tylko zdrowie, bo tam i tak liczy się pierwszy cios. Obecne ustawienie jest złote.
        /// </summary>
        private void DrawRecords(Boss boss)
        {
            foreach (Text c in columns) c.text = "";
            noRecords.text = legend.text = "";
            if (boss == null) return;
            int[] healths = boss.Final ? new[] { 100 } : Healths, damages = boss.Final || Panel.NoHit ? new[] { 0 } : Damages;
            if (!healths.Any(h => damages.Any(d => Records.Of(boss, Panel.NoHit, h, d) != null))) { noRecords.text = Texts.Of(Texts.T.NoRecords); return; }
            legend.text = Texts.Of(Texts.T.Best);
            if (damages.Length > 1) columns[0].text = "\n" + string.Join("\n", damages.Select(d => Dim("+" + d)).ToArray());
            for (int i = 0; i < healths.Length; i++)
                columns[i + 1].text = Dim(healths[i] + "%") + "\n" + string.Join("\n", damages.Select(d => BestTime(boss, healths[i], d)).ToArray());
        }

        private static string BestTime(Boss boss, int health, int damage)
        {
            Record r = Records.Of(boss, Panel.NoHit, health, damage);
            string text = Ui.OrDash(r?.Best ?? 0);
            if (health == HealthOf(boss) && damage == DamageOf(boss)) return "<color=#FFCC59>" + text + "</color>";
            return r == null || r.Wins == 0 ? Dim(text) : text;
        }

        private static string Dim(string text) => "<color=#9E9992>" + text + "</color>";
        private static int HealthOf(Boss boss) => boss.Final ? 100 : Rematch.HealthPercent;
        private static int DamageOf(Boss boss) => boss.Final || Panel.NoHit ? 0 : Rematch.ExtraDamage;
    }
}
