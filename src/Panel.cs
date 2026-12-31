using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GlobalEnums;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>
    /// Wybór walki po ikonach z dziennika łowcy, z portretem, opisem i wynikami obok. Do tego licznik w czasie walki i wynik po powrocie.
    /// Lista i podsumowanie działają tylko przy zatrzymanej grze, dzięki czemu strzałki i pad nie ruszają Hornet ani ławki.
    /// </summary>
    internal class Panel : MonoBehaviour
    {
        private const float ResultSeconds = 8f, CurtainSeconds = 0.35f, Cell = 134f;
        private const float BenchLimit = 10f;
        private const int Columns = 6, ShownRecords = 5;
        private static readonly Color Ink = new Color(0.03f, 0.03f, 0.05f, 0.92f), Silk = new Color(0.95f, 0.93f, 0.88f),
            Dim = new Color(0.62f, 0.6f, 0.57f), Gold = new Color(1f, 0.8f, 0.35f), Faded = new Color(0.55f, 0.55f, 0.55f), Disc = new Color(0.1f, 0.1f, 0.13f);

        public static Key Hotkey = Key.F7;
        private static Panel instance;
        private Font font;
        private GameObject list;
        private RectTransform grid;
        private Image portrait, curtain;
        private Text title, none, keys, bossName, about, scale, noRecords, clock, result;
        private Text[] columns;
        private Sprite ring, disc, glow;
        private readonly List<Avatar> avatars = new List<Avatar>();
        private List<Boss> bosses = new List<Boss>();
        private int selected;
        private float resultUntil, readyAt;
        private bool fromPause, busy;
        private GameObject summary;
        private Image sumPortrait;
        private Text sumName, sumWord, sumLine, sumBest, sumRecord;
        private Text[] options;
        private int option;
        private Boss last;

        private class Avatar { public RectTransform Box; public Image Icon, Ring; }

        private static readonly Texts.T[] optionTexts = { Texts.T.Again, Texts.T.Other, Texts.T.Leave };

        public static bool IsOpen => instance && instance.list.activeSelf;
        public static bool SummaryOpen => instance && instance.summary.activeSelf;

        public static void Install()
        {
            var go = new GameObject(ModInfo.Id + ".Panel") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            instance = go.AddComponent<Panel>();
            Rematch.Finished += instance.ShowResult;
        }

        // ---------- budowa ----------

        private void Awake()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            clock = Label(go.transform, 34, Silk, new Vector2(0, -470), new Vector2(900, 50));
            result = Label(go.transform, 40, Silk, new Vector2(0, 330), new Vector2(1400, 230));

            glow = Light();
            list = Picture(go.transform, new Color(0.02f, 0.02f, 0.035f)).gameObject;
            list.name = "Lista";
            Stretch(list.GetComponent<RectTransform>());
            title = Label(list.transform, 50, Silk, new Vector2(0, 465), new Vector2(1500, 70));
            grid = new GameObject("Ikony", typeof(RectTransform)).GetComponent<RectTransform>();
            grid.SetParent(list.transform, false);
            grid.anchoredPosition = new Vector2(-500, 330);
            none = Label(list.transform, 32, Dim, new Vector2(-500, 60), new Vector2(720, 120));

            Glow(list.transform, new Vector2(430, 200));
            portrait = Picture(list.transform, Color.white);
            portrait.preserveAspect = true;
            portrait.useSpriteMesh = true; // obrazki leżą w grze ciasno obok siebie, prostokąt łapałby skrawki sąsiadów
            portrait.rectTransform.anchoredPosition = new Vector2(430, 200);
            portrait.rectTransform.sizeDelta = new Vector2(780, 420);
            bossName = Label(list.transform, 42, Gold, new Vector2(430, -50), new Vector2(860, 60));
            about = Label(list.transform, 24, Dim, new Vector2(430, -135), new Vector2(840, 100));
            about.alignment = TextAnchor.UpperCenter;
            about.horizontalOverflow = HorizontalWrapMode.Wrap;
            scale = Label(list.transform, 26, Silk, new Vector2(430, -218), new Vector2(860, 40));
            noRecords = Label(list.transform, 26, Dim, new Vector2(430, -290), new Vector2(860, 40));
            columns = new[] { 95f, 330f, 555f, 760f }.Select(x => Label(list.transform, 25, Silk, new Vector2(x, -365), new Vector2(240, 220))).ToArray();
            foreach (Text c in columns) c.alignment = TextAnchor.UpperCenter;
            keys = Label(list.transform, 22, Dim, new Vector2(0, -500), new Vector2(1500, 40));
            list.SetActive(false);

            BuildSummary(go.transform);
            curtain = Picture(go.transform, Color.clear);
            Stretch(curtain.rectTransform);
            ring = Circle(119, 5);
            disc = Circle(0, 124);
        }

        /// <summary>Ekran po walce: portret, wynik i trzy możliwości.</summary>
        private void BuildSummary(Transform parent)
        {
            summary = Picture(parent, new Color(0.02f, 0.02f, 0.035f)).gameObject;
            summary.name = "Podsumowanie";
            Stretch(summary.GetComponent<RectTransform>());
            Glow(summary.transform, new Vector2(0, 270));
            sumPortrait = Picture(summary.transform, Color.white);
            sumPortrait.preserveAspect = true;
            sumPortrait.useSpriteMesh = true;
            sumPortrait.rectTransform.anchoredPosition = new Vector2(0, 270);
            sumPortrait.rectTransform.sizeDelta = new Vector2(900, 430);
            sumName = Label(summary.transform, 46, Silk, new Vector2(0, 10), new Vector2(1400, 60));
            sumWord = Label(summary.transform, 36, Silk, new Vector2(0, -50), new Vector2(1400, 50));
            sumLine = Label(summary.transform, 32, Silk, new Vector2(0, -110), new Vector2(1600, 50));
            sumBest = Label(summary.transform, 25, Dim, new Vector2(0, -162), new Vector2(1600, 40));
            sumRecord = Label(summary.transform, 32, Gold, new Vector2(0, -215), new Vector2(1400, 50));
            options = optionTexts.Select((t, i) => Label(summary.transform, 36, Silk, new Vector2(0, -310 - i * 62), new Vector2(700, 58))).ToArray();
            summary.SetActive(false);
        }

        private static Image Picture(Transform parent, Color color)
        {
            var i = new GameObject("Obraz", typeof(Image)).GetComponent<Image>();
            i.transform.SetParent(parent, false);
            i.color = color;
            i.raycastTarget = false;
            return i;
        }

        private static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        private Text Label(Transform parent, int size, Color color, Vector2 at, Vector2 box)
        {
            var t = new GameObject("Napis", typeof(Text), typeof(Outline)).GetComponent<Text>();
            t.transform.SetParent(parent, false);
            t.rectTransform.anchoredPosition = at;
            t.rectTransform.sizeDelta = box;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.lineSpacing = 1.2f;
            t.GetComponent<Outline>().effectColor = Ink;
            t.GetComponent<Outline>().effectDistance = new Vector2(2, -2);
            return t;
        }

        /// <summary>Pierścień o promieniu radius i połowie grubości half. Promień zero daje pełne koło.</summary>
        private static Sprite Circle(float radius, float half)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float r = new Vector2(x - size / 2f + 0.5f, y - size / 2f + 0.5f).magnitude;
                    tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(half - Mathf.Abs(r - radius))));
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>Miękka poświata za portretem, bo wielu bossów jest prawie czarnych jak tło.</summary>
        private void Glow(Transform parent, Vector2 at)
        {
            Image i = Picture(parent, new Color(0.13f, 0.14f, 0.19f));
            i.sprite = glow;
            i.rectTransform.anchoredPosition = at;
            i.rectTransform.sizeDelta = new Vector2(1000, 620);
        }

        private static Sprite Light()
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = 1 - Mathf.Clamp01(new Vector2(x - size / 2f + 0.5f, y - size / 2f + 0.5f).magnitude / (size / 2f));
                    tex.SetPixel(x, y, new Color(1, 1, 1, d * d * (3 - 2 * d)));
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>Krój z menu gry wczytuje się dopiero z menu, więc przy starcie moda jeszcze go nie ma.</summary>
        private void FindFont()
        {
            if (font) return;
            font = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault(f => f.name == "TrajanPro-Bold");
            if (!font) return;
            foreach (Text t in GetComponentsInChildren<Text>(true)) t.font = font;
        }

        // ---------- co klatkę ----------

        private void Update()
        {
            FindFont();
            clock.text = Rematch.Clock ? Rematch.Current.Name + "     " + Time_(Rematch.Seconds) + "     " + HitText(Rematch.Hits) : "";
            clock.color = Rematch.Hits == 0 ? Gold : Silk;
            result.enabled = Time.unscaledTime < resultUntil && !Rematch.Running && !IsOpen && !SummaryOpen;
            curtain.color = new Color(0, 0, 0, Mathf.MoveTowards(curtain.color.a, Rematch.Hidden ? 1 : 0, Time.unscaledDeltaTime / CurtainSeconds));

            Keyboard k = Keyboard.current;
            if (!IsOpen && !SummaryOpen) { if (k != null && k[Hotkey].wasPressedThisFrame) Open(); return; }
            GameManager gm = GameManager.SilentInstance;
            if (!gm || gm.GameState != GameState.PAUSED) { list.SetActive(false); summary.SetActive(false); return; }
            if (Time.unscaledTime < readyAt || busy) return;
            if (SummaryOpen) SummaryControls(k); else Controls(k);
        }

        /// <summary>Te same klawisze i przyciski co w menu gry, razem ze zmienionymi przez gracza.</summary>
        private void Controls(Keyboard k)
        {
            HeroActions a = InputHandler.Instance.inputActions;
            Platform.MenuActions menu = Platform.Current.GetMenuAction(a, ignoreAttack: true);
            if (menu == Platform.MenuActions.Cancel || a.Pause.WasPressed || k != null && (k.escapeKey.wasPressedThisFrame || k[Hotkey].wasPressedThisFrame)) { Close(); return; }
            if (menu == Platform.MenuActions.Submit || k != null && k.enterKey.wasPressedThisFrame) { Choose(); return; }
            if (a.Right.WasPressed || k != null && k.rightArrowKey.wasPressedThisFrame) Move(1);
            else if (a.Left.WasPressed || k != null && k.leftArrowKey.wasPressedThisFrame) Move(-1);
            else if (a.Down.WasPressed || k != null && k.downArrowKey.wasPressedThisFrame) MoveRow(1);
            else if (a.Up.WasPressed || k != null && k.upArrowKey.wasPressedThisFrame) MoveRow(-1);

            Mouse m = Mouse.current;
            if (m == null || !m.leftButton.wasPressedThisFrame) return;
            int hit = avatars.FindIndex(v => v.Box.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(v.Box, m.position.ReadValue(), null));
            if (hit < 0) return;
            if (hit == selected) Choose(); else { selected = hit; Draw(); }
        }

        private void SummaryControls(Keyboard k)
        {
            HeroActions a = InputHandler.Instance.inputActions;
            Platform.MenuActions menu = Platform.Current.GetMenuAction(a, ignoreAttack: true);
            if (menu == Platform.MenuActions.Cancel || a.Pause.WasPressed || k != null && k.escapeKey.wasPressedThisFrame) { Pick(Texts.T.Leave); return; }
            if (menu == Platform.MenuActions.Submit || k != null && k.enterKey.wasPressedThisFrame) { Pick(optionTexts[option]); return; }
            int by = a.Down.WasPressed || k != null && k.downArrowKey.wasPressedThisFrame ? 1 : a.Up.WasPressed || k != null && k.upArrowKey.wasPressedThisFrame ? -1 : 0;
            if (by != 0) { option = (option + by + options.Length) % options.Length; DrawOptions(); }
            Mouse m = Mouse.current;
            if (m == null || !m.leftButton.wasPressedThisFrame) return;
            int hit = System.Array.FindIndex(options, o => RectTransformUtility.RectangleContainsScreenPoint(o.rectTransform, m.position.ReadValue(), null));
            if (hit >= 0) Pick(optionTexts[hit]);
        }

        private void Pick(Texts.T what)
        {
            if (what == Texts.T.Other) { OpenList(false); summary.SetActive(false); return; }
            StartCoroutine(CloseList(true, what == Texts.T.Again ? last : null));
        }

        // ---------- otwieranie i zamykanie ----------

        /// <summary>Skrót: zatrzymuje grę i od razu pokazuje listę.</summary>
        public static void Open()
        {
            string reason = Rematch.WhyNot();
            if (reason != null) { Log.Info("lista walk zamknięta: " + reason); return; }
            if (!instance.busy) instance.StartCoroutine(instance.PauseAndOpen());
        }

        private IEnumerator PauseAndOpen()
        {
            busy = true;
            try { yield return GameManager.instance.PauseGameToggle(false); }
            finally { busy = false; }
            if (GameManager.instance.GameState == GameState.PAUSED) OpenList(false);
        }

        public static void OpenFromPause() => instance.OpenList(true);

        private void OpenList(bool pauseMenu)
        {
            fromPause = pauseMenu;
            bosses = Boss.Beaten().ToList();
            selected = Mathf.Clamp(selected, 0, Mathf.Max(0, bosses.Count - 1));
            InputHandler.Instance.StopUIInput();
            readyAt = Time.unscaledTime + 0.15f; // to samo naciśnięcie, które otworzyło listę, nie wybiera jeszcze walki
            list.SetActive(true);
            Draw();
        }

        public static void Close() => instance.StartCoroutine(instance.CloseList(!instance.fromPause, null));

        public static void Choose()
        {
            if (instance.bosses.Count > 0) instance.StartCoroutine(instance.CloseList(true, instance.bosses[instance.selected]));
        }

        private IEnumerator CloseList(bool resume, Boss fight)
        {
            busy = true;
            try
            {
                yield return null; // to samo naciśnięcie nie może trafić jeszcze do menu pauzy
                InputHandler.Instance.StartUIInput();
                if (resume) yield return GameManager.instance.PauseGameToggleByMenu();
                else if (PauseEntry.Button) EventSystem.current.SetSelectedGameObject(PauseEntry.Button);
                list.SetActive(false);
                summary.SetActive(false);
            }
            finally { busy = false; }
            if (fight != null) Rematch.TryStart(fight);
        }

        public static void Move(int by) => instance.MoveBy(by);

        private void MoveBy(int by)
        {
            if (bosses.Count == 0) return;
            selected = (selected + by + bosses.Count) % bosses.Count;
            Draw();
        }

        private void MoveRow(int by)
        {
            int to = selected + by * Columns;
            if (to >= bosses.Count && selected / Columns < (bosses.Count - 1) / Columns) to = bosses.Count - 1;
            if (to < 0 || to >= bosses.Count) return;
            selected = to;
            Draw();
        }

        // ---------- rysowanie ----------

        private void Draw()
        {
            title.text = Texts.Of(Texts.T.Mod);
            keys.text = Texts.Of(Texts.T.Keys);
            none.text = bosses.Count == 0 ? Texts.Of(Texts.T.None) : "";
            while (avatars.Count < bosses.Count) avatars.Add(NewAvatar(avatars.Count));
            for (int i = 0; i < avatars.Count; i++)
            {
                bool used = i < bosses.Count;
                avatars[i].Box.gameObject.SetActive(used);
                if (!used) continue;
                Sprite icon = bosses[i].Entry ? bosses[i].Entry.IconSprite : null;
                avatars[i].Icon.sprite = icon;
                avatars[i].Icon.enabled = icon;
                avatars[i].Icon.color = i == selected ? Color.white : Faded;
                avatars[i].Ring.enabled = i == selected;
            }

            Boss boss = bosses.Count > 0 ? bosses[selected] : null;
            portrait.sprite = boss != null && boss.Entry ? boss.Entry.EnemySprite : null;
            portrait.enabled = portrait.sprite;
            bossName.text = boss != null ? boss.Name : "";
            about.text = boss != null && boss.Entry ? boss.Entry.Description.ToString() : "";
            scale.text = boss == null ? "" : Texts.Of(Texts.T.Health) + " " + Rematch.HealthPercent + "%     " + Texts.Of(Texts.T.Damage) + " x" + Rematch.DamageMultiplier;
            DrawRecords(boss);
        }

        private Avatar NewAvatar(int i)
        {
            var box = new GameObject("Ikona", typeof(RectTransform)).GetComponent<RectTransform>();
            box.SetParent(grid, false);
            box.anchoredPosition = new Vector2((i % Columns - (Columns - 1) / 2f) * Cell, -(i / Columns) * Cell);
            box.sizeDelta = new Vector2(Cell, Cell);
            Image back = Picture(box, Disc);
            back.sprite = disc;
            back.rectTransform.sizeDelta = new Vector2(Cell - 18, Cell - 18);
            back.gameObject.AddComponent<Mask>();
            var a = new Avatar { Box = box, Icon = Picture(back.transform, Color.white), Ring = Picture(box, Gold) };
            a.Icon.useSpriteMesh = true;
            a.Icon.preserveAspect = true;
            a.Icon.rectTransform.sizeDelta = new Vector2(Cell - 18, Cell - 18);
            a.Ring.sprite = ring;
            a.Ring.rectTransform.sizeDelta = new Vector2(Cell - 4, Cell - 4);
            return a;
        }

        /// <summary>Wiersz na każde ustawienie, przy którym ta walka już była. Obecne ustawienie jest złote.</summary>
        private void DrawRecords(Boss boss)
        {
            foreach (Text c in columns) c.text = "";
            noRecords.text = "";
            if (boss == null) return;
            Record[] all = Records.Of(boss);
            if (all.Length == 0) { noRecords.text = Texts.Of(Texts.T.NoRecords); return; }
            bool Current(Record r) => r.Health == Rematch.HealthPercent && r.Damage == Rematch.DamageMultiplier;
            Record[] shown = all.Where(Current).Concat(all.Where(r => !Current(r))).Take(ShownRecords).ToArray();
            void Column(int i, string head, System.Func<Record, string> value) => columns[i].text =
                "<color=#9E9992>" + head + "</color>\n" + string.Join("\n", shown.Select(r => Current(r) ? "<color=#FFCC59>" + value(r) + "</color>" : value(r)).ToArray());
            Column(0, Texts.Of(Texts.T.Scale), r => r.Health + "%  x" + r.Damage);
            Column(1, Texts.Of(Texts.T.Best), r => r.Best > 0 ? Time_(r.Best) : "-");
            Column(2, Texts.Of(Texts.T.Clean), r => r.BestClean > 0 ? Time_(r.BestClean) : "-");
            Column(3, Texts.Of(Texts.T.Wins), r => r.Wins + "/" + r.Tries);
        }

        private void ShowResult(Boss boss, Outcome outcome, float seconds, int hits, bool record)
        {
            Texts.T word = outcome == Outcome.Won ? Texts.T.Won : outcome == Outcome.Lost ? Texts.T.Lost : Texts.T.Left;
            result.text = boss.Name + "\n" + Texts.Of(word) + "     " + Time_(seconds) + "     " + HitText(hits) + (record ? "\n" + Texts.Of(Texts.T.Record) : "");
            result.color = outcome == Outcome.Won && hits == 0 ? Gold : Silk;
            resultUntil = Time.unscaledTime + ResultSeconds;
            if (outcome != Outcome.Left) StartCoroutine(Summarize(boss, outcome, seconds, hits, record));
        }

        /// <summary>Czeka, aż Hornet usiądzie na ławce, zatrzymuje grę i pokazuje podsumowanie. Gdy się nie da, zostaje sam napis z wynikiem.</summary>
        private IEnumerator Summarize(Boss boss, Outcome outcome, float seconds, int hits, bool record)
        {
            float limit = Time.unscaledTime + BenchLimit;
            while (Rematch.WhyNot() != null && Time.unscaledTime < limit) yield return null;
            if (Rematch.WhyNot() != null || busy) { Log.Info("bez podsumowania: " + (Rematch.WhyNot() ?? "otwarta lista")); yield break; }
            busy = true;
            try { yield return GameManager.instance.PauseGameToggle(false); }
            finally { busy = false; }
            if (GameManager.instance.GameState != GameState.PAUSED) yield break;

            last = boss;
            option = 0;
            InputHandler.Instance.StopUIInput();
            readyAt = Time.unscaledTime + 0.4f; // ciosy zadawane jeszcze przed chwilą nie wybierają opcji
            Record best = Records.Of(boss).FirstOrDefault(r => r.Health == Rematch.UsedHealth && r.Damage == Rematch.UsedDamage);
            sumPortrait.sprite = boss.Entry ? boss.Entry.EnemySprite : null;
            sumPortrait.enabled = sumPortrait.sprite;
            sumName.text = boss.Name;
            sumWord.text = Texts.Of(outcome == Outcome.Won ? Texts.T.Won : Texts.T.Lost);
            sumWord.color = outcome == Outcome.Won ? Gold : Dim;
            sumLine.text = Time_(seconds) + "     " + HitText(hits) + "     " + Rematch.UsedHealth + "%  x" + Rematch.UsedDamage;
            sumBest.text = best == null ? "" : Texts.Of(Texts.T.Best) + " " + (best.Best > 0 ? Time_(best.Best) : "-") + "     " + Texts.Of(Texts.T.Clean) + " " + (best.BestClean > 0 ? Time_(best.BestClean) : "-") + "     " + Texts.Of(Texts.T.Wins) + " " + best.Wins + "/" + best.Tries;
            sumRecord.text = record ? Texts.Of(Texts.T.Record) : "";
            DrawOptions();
            summary.SetActive(true);
        }

        private void DrawOptions()
        {
            for (int i = 0; i < options.Length; i++)
            {
                options[i].text = Texts.Of(optionTexts[i]);
                options[i].color = i == option ? Gold : Silk;
                options[i].fontSize = i == option ? 42 : 34;
            }
        }

        private static string HitText(int hits) => hits == 0 ? Texts.Of(Texts.T.NoHit) : string.Format(Texts.Of(Texts.T.Hits), hits);

        private static string Time_(float s) => string.Format("{0}:{1:00}.{2:00}", (int)s / 60, (int)s % 60, (int)(s * 100) % 100);
    }
}
