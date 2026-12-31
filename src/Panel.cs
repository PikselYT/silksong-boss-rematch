using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using GlobalEnums;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>
    /// Sterowanie ekranami walk: lista na ławce albo na arenie, podsumowanie na arenie i licznik w czasie walki.
    /// Na ławce lista działa tylko przy zatrzymanej grze, na arenie Hornet jest po walce unieruchomiona, więc strzałki i pad nią nie ruszają.
    /// </summary>
    internal class Panel : MonoBehaviour
    {
        private const float CurtainSeconds = 0.35f, FadeSeconds = 0.25f;

        private enum From { Shortcut, PauseMenu, Summary }

        public static Key Hotkey = Key.F7;
        /// <summary>Wybrany rodzaj walki. Zapamiętuje się w ustawieniach.</summary>
        public static ConfigEntry<FightKind> Kind;
        public static ConfigEntry<BossHealth> Health;
        public static ConfigEntry<BossDamage> Damage;
        public static bool NoHit => Kind.Value == FightKind.BezTrafienia;
        private static Panel instance;
        private Font font;
        private ListView list;
        private SummaryView summary;
        private Image curtain, clockIcon;
        private Text clock;
        private List<Boss> bosses = new List<Boss>();
        private int selected;
        private float readyAt;
        private From from;
        private bool busy, dragging;
        private Boss last;

        public static bool IsOpen => instance && instance.list.Shown;
        public static bool SummaryOpen => instance && instance.summary.Shown;

        public static void Install()
        {
            var go = new GameObject(ModInfo.Id + ".Panel") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            instance = go.AddComponent<Panel>();
            Rematch.Finished += instance.ShowSummary;
        }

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

            clock = Ui.Label(go.transform, 22, Ui.Silk, new Vector2(-36, -30), new Vector2(400, 64), TextAnchor.UpperRight);
            clockIcon = Ui.Art_(go.transform, Art.Time, Vector2.zero, 0.2f);
            foreach (RectTransform r in new[] { clock.rectTransform, clockIcon.rectTransform }) r.anchorMin = r.anchorMax = Vector2.one;
            clock.rectTransform.pivot = Vector2.one;
            clockIcon.gameObject.SetActive(false);
            summary = new SummaryView(go.transform);
            list = new ListView(go.transform);
            curtain = Ui.Picture(go.transform, Color.clear);
            Ui.Stretch(curtain.rectTransform);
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
            DrawClock();
            curtain.color = new Color(0, 0, 0, Mathf.MoveTowards(curtain.color.a, Rematch.Hidden ? 1 : 0, Time.unscaledDeltaTime / CurtainSeconds));
            Fade(list.Group);
            Fade(summary.Group);
            if (IsOpen) list.Animate(false);

            Keyboard k = Keyboard.current;
            if (!IsOpen && !SummaryOpen) { if (k != null && k[Hotkey].wasPressedThisFrame) Open(); return; }
            GameManager gm = GameManager.SilentInstance;
            bool allowed = gm && (Rematch.Concluded || from != From.Summary && !SummaryOpen && gm.GameState == GameState.PAUSED);
            if (!allowed) { if (!Rematch.Hidden || curtain.color.a >= 1) HideAll(); return; } // po wyborze ekran znika dopiero pod zasłoną
            if (Time.unscaledTime < readyAt || busy) return;
            if (IsOpen) Controls(k); else SummaryControls(k);
        }

        /// <summary>Na arenie gra nie jest zatrzymana i chowa kursor, a nasze ekrany da się obsłużyć też myszą.</summary>
        private void LateUpdate()
        {
            if (!Rematch.Concluded || !(IsOpen || SummaryOpen)) return;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private static void Fade(CanvasGroup g)
        {
            if (g.gameObject.activeSelf) g.alpha = Mathf.MoveTowards(g.alpha, 1, Time.unscaledDeltaTime / FadeSeconds);
        }

        private void DrawClock()
        {
            bool on = Rematch.Clock;
            if (on && !clockIcon.gameObject.activeSelf) Art.Load();
            clockIcon.gameObject.SetActive(on);
            string time = Ui.Time_(Rematch.Seconds);
            clock.text = on ? time + "\n" + (Rematch.NoHit ? Texts.Of(Texts.T.Clean) : Ui.HitText(Rematch.Hits)) : "";
            clock.color = Rematch.NoHit ? Ui.Gold : Ui.Silk;
            clockIcon.color = clock.color;
            if (on) clockIcon.rectTransform.anchoredPosition = new Vector2(-36 - TimeWidth(time) - 22, -43);
        }

        /// <summary>Szerokość samego czasu, żeby klepsydra stała tuż przy nim, a nie przy dłuższym wierszu pod spodem.</summary>
        private float TimeWidth(string time)
        {
            var settings = clock.GetGenerationSettings(clock.rectTransform.rect.size);
            return clock.cachedTextGeneratorForLayout.GetPreferredWidth(time, settings) / clock.pixelsPerUnit;
        }

        /// <summary>Te same klawisze i przyciski co w menu gry, razem ze zmienionymi przez gracza.</summary>
        private void Controls(Keyboard k)
        {
            HeroActions a = InputHandler.Instance.inputActions;
            Platform.MenuActions menu = Platform.Current.GetMenuAction(a, ignoreAttack: true);
            bool back = menu == Platform.MenuActions.Cancel || a.Pause.WasPressed || k != null && k.escapeKey.wasPressedThisFrame;
            if (back && list.Setup.On) { ShowSetup(false); return; }
            if (back || k != null && k[Hotkey].wasPressedThisFrame) { Close(); return; }
            if (menu == Platform.MenuActions.Submit || k != null && k.enterKey.wasPressedThisFrame) { if (list.Setup.On) Use(list.Setup.Selected); else ShowSetup(true); return; }
            if (a.PaneLeft.WasPressed || a.PaneRight.WasPressed || k != null && k.tabKey.wasPressedThisFrame) { ChooseKind(!NoHit); return; }
            int across = a.Right.WasPressed || k != null && k.rightArrowKey.wasPressedThisFrame ? 1 : a.Left.WasPressed || k != null && k.leftArrowKey.wasPressedThisFrame ? -1 : 0;
            int down = across != 0 ? 0 : a.Down.WasPressed || k != null && k.downArrowKey.wasPressedThisFrame ? 1 : a.Up.WasPressed || k != null && k.upArrowKey.wasPressedThisFrame ? -1 : 0;
            if (list.Setup.On)
            {
                if (across != 0) Change(list.Setup.Selected, across);
                else if (down != 0) MoveSetup(down);
            }
            else if (across != 0) MoveBy(across);
            else if (down != 0) MoveRow(down);

            Mouse m = Mouse.current;
            if (m == null) return;
            float wheel = m.scroll.ReadValue().y;
            if (wheel != 0) list.Scroll(wheel < 0 ? 1 : -1);
            dragging = m.leftButton.isPressed && (dragging || m.leftButton.wasPressedThisFrame && list.OnBar(m.position.ReadValue()));
            if (dragging) { list.DragBar(m.position.ReadValue()); return; }
            if (!m.leftButton.wasPressedThisFrame) return;
            int kind = list.KindUnder(m.position.ReadValue());
            if (kind >= 0) { ChooseKind(kind == 1); return; }
            Texts.T? row = list.Setup.RowUnder(m.position.ReadValue());
            if (row != null) { list.Setup.Point(row.Value); Use(row.Value); return; }
            int hit = list.IconUnder(m.position.ReadValue());
            if (hit < 0) return;
            Select(hit);
            ShowSetup(true);
        }

        // ---------- ustawienia walki ----------

        /// <summary>Po wyborze bossa wskaźnik staje na „Walcz”, a wyżej są modyfikatory. Cofnięcie wraca do ikon.</summary>
        private void ShowSetup(bool on)
        {
            if (on && bosses.Count == 0) return;
            if (on) Ui.PlaySubmit(); else Ui.PlayCancel();
            list.Setup.Show(on);
            readyAt = Time.unscaledTime + 0.15f; // to samo naciśnięcie nie zaczyna od razu walki ani nie zamyka listy
            list.Draw(bosses, selected);
        }

        private void MoveSetup(int by)
        {
            Texts.T before = list.Setup.Selected;
            list.Setup.Move(by);
            if (list.Setup.Selected == before) return;
            Ui.PlayMove();
            list.Draw(bosses, selected);
        }

        /// <summary>Zatwierdzenie albo kliknięcie wiersza: „Walcz” zaczyna walkę, a modyfikator przechodzi na następną wartość.</summary>
        private void Use(Texts.T row)
        {
            if (row == Texts.T.Fight) Choose(); else Change(row, 1);
        }

        private void Change(Texts.T row, int by)
        {
            if (row == Texts.T.Kind) { ChooseKind(!NoHit); return; }
            if (row == Texts.T.Health) Health.Value = Next((BossHealth)Rematch.HealthPercent, by);
            else if (row == Texts.T.Damage) Damage.Value = Next((BossDamage)Rematch.ExtraDamage, by);
            else return;
            Ui.PlayMove();
            list.Draw(bosses, selected);
        }

        private static E Next<E>(E now, int by)
        {
            var all = (E[])System.Enum.GetValues(typeof(E));
            return all[(System.Array.IndexOf(all, now) + by + all.Length) % all.Length];
        }

        private void ChooseKind(bool noHit)
        {
            if (noHit == NoHit) return;
            Kind.Value = noHit ? FightKind.BezTrafienia : FightKind.Zwykla;
            Ui.PlayMove();
            list.Draw(bosses, selected);
        }

        private void SummaryControls(Keyboard k)
        {
            HeroActions a = InputHandler.Instance.inputActions;
            Platform.MenuActions menu = Platform.Current.GetMenuAction(a, ignoreAttack: true);
            if (menu == Platform.MenuActions.Cancel || a.Pause.WasPressed || k != null && k.escapeKey.wasPressedThisFrame) { Pick(Texts.T.Leave); return; }
            if (menu == Platform.MenuActions.Submit || k != null && k.enterKey.wasPressedThisFrame) { Pick(summary.Selected); return; }
            int by = a.Down.WasPressed || k != null && k.downArrowKey.wasPressedThisFrame ? 1 : a.Up.WasPressed || k != null && k.upArrowKey.wasPressedThisFrame ? -1 : 0;
            if (by != 0) { summary.Move(by); Ui.PlayMove(); }
            Mouse m = Mouse.current;
            if (m == null || !m.leftButton.wasPressedThisFrame) return;
            int hit = summary.OptionUnder(m.position.ReadValue());
            if (hit >= 0) { summary.Point(hit); Pick(summary.Selected); }
        }

        // ---------- podsumowanie ----------

        private void ShowSummary(Boss boss, Outcome outcome, float seconds, int hits, bool record)
        {
            Art.Load();
            last = boss;
            summary.Fill(boss, outcome, seconds, hits, record);
            Show(summary.Group);
            readyAt = Time.unscaledTime + 0.6f; // ciosy zadawane jeszcze przed chwilą nie wybierają opcji
        }

        private void Pick(Texts.T what)
        {
            if (what == Texts.T.Leave) Ui.PlayCancel(); else Ui.PlaySubmit();
            if (what == Texts.T.Other) OpenList(From.Summary);
            else
            {
                if (what == Texts.T.Again) UseSame();
                Rematch.Leave(what == Texts.T.Again ? last : null);
            }
        }

        /// <summary>„Powtórz” to ta sama walka co w podsumowaniu, także gdy ustawienia zmieniły się potem na liście.</summary>
        private void UseSame()
        {
            Kind.Value = Rematch.NoHit ? FightKind.BezTrafienia : FightKind.Zwykla;
            if (last.Final) return;
            Health.Value = (BossHealth)Rematch.UsedHealth;
            if (!Rematch.NoHit) Damage.Value = (BossDamage)Rematch.UsedDamage;
        }

        // ---------- lista ----------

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
            if (GameManager.instance.GameState == GameState.PAUSED) OpenList(From.Shortcut);
        }

        public static void OpenFromPause() => instance.OpenList(From.PauseMenu);

        private void OpenList(From where)
        {
            Art.Load();
            from = where;
            // na arenie gra „nie pamięta" wygranej z tym bossem, więc lista pochodzi sprzed walki
            bosses = (where == From.Summary ? Rematch.Choices : Boss.Beaten()).ToList();
            if (where == From.Summary) selected = bosses.IndexOf(last);
            else { InputHandler.Instance.StopUIInput(); PauseMenuVisible(false); }
            selected = Mathf.Clamp(selected, 0, Mathf.Max(0, bosses.Count - 1));
            readyAt = Time.unscaledTime + 0.15f; // to samo naciśnięcie, które otworzyło listę, nie wybiera jeszcze walki
            Show(list.Group);
            list.Setup.Show(false);
            list.Draw(bosses, selected);
            list.Animate(true);
            if (where == From.Summary) summary.Group.gameObject.SetActive(false);
        }

        private static void Show(CanvasGroup g)
        {
            g.alpha = 0;
            g.gameObject.SetActive(true);
        }

        /// <summary>Lista jest półprzezroczysta, więc menu pauzy pod nią musi zniknąć.</summary>
        private static void PauseMenuVisible(bool on)
        {
            MenuScreen pause = UIManager.instance ? UIManager.instance.pauseMenuScreen : null;
            if (pause && pause.ScreenCanvasGroup) pause.ScreenCanvasGroup.alpha = on ? 1 : 0;
        }

        private void HideAll()
        {
            list.Group.gameObject.SetActive(false);
            summary.Group.gameObject.SetActive(false);
        }

        public static void Close()
        {
            Ui.PlayCancel();
            if (instance.from != From.Summary) { instance.StartCoroutine(instance.CloseList(instance.from == From.Shortcut, null)); return; }
            instance.list.Group.gameObject.SetActive(false);
            Show(instance.summary.Group);
            instance.readyAt = Time.unscaledTime + 0.15f;
        }

        public static void Choose()
        {
            if (instance.bosses.Count == 0) return;
            Ui.PlaySubmit();
            Boss boss = instance.bosses[instance.selected];
            if (instance.from == From.Summary) Rematch.Leave(boss);
            else instance.StartCoroutine(instance.CloseList(true, boss));
        }

        private IEnumerator CloseList(bool resume, Boss fight)
        {
            busy = true;
            try
            {
                yield return null; // to samo naciśnięcie nie może trafić jeszcze do menu pauzy
                InputHandler.Instance.StartUIInput();
                if (resume) yield return GameManager.instance.PauseGameToggleByMenu();
                else
                {
                    PauseMenuVisible(true);
                    if (PauseEntry.Button) EventSystem.current.SetSelectedGameObject(PauseEntry.Button);
                }
                if (fight == null) HideAll();
            }
            finally { busy = false; }
            if (fight != null && !Rematch.TryStart(fight)) HideAll();
        }

        public static void Move(int by) => instance.MoveBy(by);

        private void MoveBy(int by)
        {
            if (bosses.Count > 0) Select((selected + by + bosses.Count) % bosses.Count);
        }

        private void MoveRow(int by)
        {
            int to = selected + by * list.Columns;
            if (to >= bosses.Count && selected / list.Columns < (bosses.Count - 1) / list.Columns) to = bosses.Count - 1;
            if (to >= 0 && to < bosses.Count) Select(to);
        }

        private void Select(int to)
        {
            if (to != selected) Ui.PlayMove();
            selected = to;
            list.Draw(bosses, selected);
        }
    }
}
