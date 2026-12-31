using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Lista walk na ławce, licznik w czasie walki i wynik po powrocie.</summary>
    internal class Panel : MonoBehaviour
    {
        private const float ResultSeconds = 8f;
        private static readonly Color Ink = new Color(0.03f, 0.03f, 0.05f, 0.92f), Silk = new Color(0.95f, 0.93f, 0.88f),
            Dim = new Color(0.6f, 0.58f, 0.55f), Gold = new Color(1f, 0.8f, 0.35f);

        public static Key Hotkey = Key.F7;
        private static Panel instance;
        private Font font;
        private GameObject list;
        private Text title, rows, keys, clock, result;
        private List<Boss> bosses = new List<Boss>();
        private int selected;
        private float resultUntil;

        public static bool IsOpen => instance && instance.list.activeSelf;

        public static void Install()
        {
            var go = new GameObject(ModInfo.Id + ".Panel") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            instance = go.AddComponent<Panel>();
            Rematch.Finished += instance.ShowResult;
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
            scaler.matchWidthOrHeight = 1;

            list = new GameObject("Lista", typeof(Image));
            list.transform.SetParent(go.transform, false);
            ((RectTransform)list.transform).sizeDelta = new Vector2(1000, 560);
            list.GetComponent<Image>().color = Ink;
            title = Label(list.transform, 44, Silk, new Vector2(0, 215), new Vector2(940, 70));
            rows = Label(list.transform, 34, Silk, Vector2.zero, new Vector2(940, 340));
            keys = Label(list.transform, 22, Dim, new Vector2(0, -235), new Vector2(940, 40));
            clock = Label(go.transform, 34, Silk, new Vector2(0, -470), new Vector2(900, 50));
            result = Label(go.transform, 40, Silk, new Vector2(0, 330), new Vector2(1400, 170));
            list.SetActive(false);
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
            t.raycastTarget = false;
            t.lineSpacing = 1.25f;
            t.GetComponent<Outline>().effectColor = Ink;
            t.GetComponent<Outline>().effectDistance = new Vector2(2, -2);
            return t;
        }

        /// <summary>Krój z menu gry wczytuje się dopiero z menu, więc przy starcie moda jeszcze go nie ma.</summary>
        private void FindFont()
        {
            if (font) return;
            font = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault(f => f.name == "TrajanPro-Bold");
            if (!font) return;
            foreach (Text t in GetComponentsInChildren<Text>(true)) t.font = font;
        }

        private void Update()
        {
            FindFont();
            clock.text = Rematch.Clock ? Rematch.Current.Name + "     " + Time_(Rematch.Seconds) + "     " + HitText(Rematch.Hits) : "";
            clock.color = Rematch.Hits == 0 ? Gold : Silk;
            result.enabled = Time.unscaledTime < resultUntil && !Rematch.Running;

            Keyboard k = Keyboard.current;
            if (k == null) return;
            if (!IsOpen) { if (k[Hotkey].wasPressedThisFrame) Open(); return; }
            if (Rematch.WhyNot() != null || k[Hotkey].wasPressedThisFrame || k.escapeKey.wasPressedThisFrame) { Close(); return; }
            if (k.downArrowKey.wasPressedThisFrame) Move(1);
            if (k.upArrowKey.wasPressedThisFrame) Move(-1);
            if (k.enterKey.wasPressedThisFrame) Choose();
        }

        public static void Open() => instance.OpenList();
        public static void Move(int by) => instance.MoveBy(by);
        public static void Choose() => instance.Fight();

        private void OpenList()
        {
            string reason = Rematch.WhyNot();
            if (reason != null) { Log.Info("lista walk zamknięta: " + reason); return; }
            bosses = Boss.Beaten().ToList();
            selected = Mathf.Clamp(selected, 0, Mathf.Max(0, bosses.Count - 1));
            GameManager.instance.inputHandler.StopAcceptingInput();
            list.SetActive(true);
            Draw();
        }

        private void Close()
        {
            list.SetActive(false);
            GameManager gm = GameManager.SilentInstance;
            if (gm) gm.inputHandler.StartAcceptingInput();
        }

        private void MoveBy(int by)
        {
            if (bosses.Count == 0) return;
            selected = (selected + by + bosses.Count) % bosses.Count;
            Draw();
        }

        private void Fight()
        {
            if (bosses.Count == 0) return;
            Boss boss = bosses[selected];
            Close();
            Rematch.TryStart(boss);
        }

        private void Draw()
        {
            title.text = Texts.Of(Texts.T.Title);
            keys.text = Texts.Of(Texts.T.Keys);
            rows.text = bosses.Count == 0 ? Texts.Of(Texts.T.None) : string.Join("\n", bosses.Select((b, i) =>
                i == selected ? "<color=#FFCC59>" + b.Name + "</color>" : b.Name).ToArray());
        }

        private void ShowResult(Boss boss, Outcome outcome, float seconds, int hits)
        {
            Texts.T word = outcome == Outcome.Won ? Texts.T.Won : outcome == Outcome.Lost ? Texts.T.Lost : Texts.T.Left;
            result.text = boss.Name + "\n" + Texts.Of(word) + "     " + Time_(seconds) + "     " + HitText(hits);
            result.color = outcome == Outcome.Won && hits == 0 ? Gold : Silk;
            resultUntil = Time.unscaledTime + ResultSeconds;
        }

        private static string HitText(int hits) => hits == 0 ? Texts.Of(Texts.T.NoHit) : string.Format(Texts.Of(Texts.T.Hits), hits);

        private static string Time_(float s) => string.Format("{0}:{1:00}.{2:00}", (int)s / 60, (int)s % 60, (int)(s * 100) % 100);
    }
}
