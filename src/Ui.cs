using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Klocki, z których zbudowane są oba ekrany: obraz, napis, ozdoba z gry i jej animacja.</summary>
    internal static class Ui
    {
        public static readonly Color Ink = new Color(0.03f, 0.03f, 0.05f, 0.92f), Silk = new Color(0.95f, 0.93f, 0.88f),
            Dim = new Color(0.62f, 0.6f, 0.57f), Gold = new Color(1f, 0.8f, 0.35f);
        private static Sprite glow;

        public static CanvasGroup Screen(Transform parent, string name, float dark)
        {
            Image back = Picture(parent, new Color(0.012f, 0.012f, 0.025f, dark));
            back.name = name;
            Stretch(back.rectTransform);
            var group = back.gameObject.AddComponent<CanvasGroup>();
            Image dust = Art_(back.transform, Art.Dust, Vector2.zero, 1);
            dust.color = new Color(1, 1, 1, 0.1f);
            dust.gameObject.AddComponent<Drift>();
            return group;
        }

        public static Image Picture(Transform parent, Color color)
        {
            var i = new GameObject("Obraz", typeof(Image)).GetComponent<Image>();
            i.transform.SetParent(parent, false);
            i.color = color;
            i.raycastTarget = false;
            return i;
        }

        public static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        /// <summary>Ozdoba z gry. Dopóki grafiki nie ma, jest niewidoczna; pojawia się w <see cref="Ornament.OnEnable"/>.</summary>
        public static Image Art_(Transform parent, string name, Vector2 at, float size) => Art_(parent, new[] { name }, at, size, 0);

        public static Image Art_(Transform parent, string[] frames, Vector2 at, float size, float perSecond, bool loop = false)
        {
            Image i = Picture(parent, Color.white);
            i.name = frames[0];
            i.useSpriteMesh = true;
            i.enabled = false;
            i.rectTransform.anchoredPosition = at;
            var o = i.gameObject.AddComponent<Ornament>();
            o.Set(i, frames, size, perSecond, loop);
            return i;
        }

        /// <summary>Portret bossa na jedwabnej poświacie. Wielu bossów jest prawie czarnych, więc pod spodem jest też miękkie światło.</summary>
        public static Image Portrait(Transform parent, Vector2 at, Vector2 box)
        {
            Image light = Picture(parent, new Color(0.24f, 0.26f, 0.34f, 0.75f));
            light.sprite = glow ? glow : glow = Light();
            light.rectTransform.anchoredPosition = at;
            light.rectTransform.sizeDelta = new Vector2(box.x * 1.15f, box.y * 1.5f);
            Image web = Art_(parent, Art.Web, at, box.y * 1.45f / 397f);
            web.color = new Color(0.8f, 0.85f, 1f, 0.5f);
            web.gameObject.AddComponent<Breathe>();
            Image p = Picture(parent, Color.white);
            p.preserveAspect = true;
            p.useSpriteMesh = true; // obrazki leżą w grze ciasno obok siebie, prostokąt łapałby skrawki sąsiadów
            p.rectTransform.anchoredPosition = at;
            p.rectTransform.sizeDelta = box;
            return p;
        }

        public static Text Label(Transform parent, int size, Color color, Vector2 at, Vector2 box, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var t = new GameObject("Napis", typeof(Text), typeof(Outline)).GetComponent<Text>();
            t.transform.SetParent(parent, false);
            t.rectTransform.anchoredPosition = at;
            t.rectTransform.sizeDelta = box;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.lineSpacing = 1.2f;
            t.GetComponent<Outline>().effectColor = Ink;
            t.GetComponent<Outline>().effectDistance = new Vector2(2, -2);
            return t;
        }

        public static string Time_(float s) => string.Format("{0}:{1:00}.{2:00}", (int)s / 60, (int)s % 60, (int)(s * 100) % 100);
        public static string OrDash(float s) => s > 0 ? Time_(s) : "-";
        public static string HitText(int hits) => hits == 0 ? Texts.Of(Texts.T.NoHit) : string.Format(Texts.Of(Texts.T.Hits), hits);

        /// <summary>Koło o promieniu radius i połowie grubości half. Promień zero daje pełne koło.</summary>
        public static Sprite Circle(float radius, float half) => Paint(256, r => Mathf.Clamp01(half - Mathf.Abs(r - radius)));

        private static Sprite Light() => Paint(128, r => { float d = 1 - Mathf.Clamp01(r / 64); return d * d * (3 - 2 * d); });

        private static Sprite Paint(int size, System.Func<float, float> alpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    tex.SetPixel(x, y, new Color(1, 1, 1, alpha(new Vector2(x - size / 2f + 0.5f, y - size / 2f + 0.5f).magnitude)));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        // ---------- dźwięki z menu gry ----------

        private static MenuAudioController Audio => UIManager.instance ? UIManager.instance.uiAudioPlayer : null;
        public static void PlayMove() { if (Audio) Audio.PlaySelect(); }
        public static void PlaySubmit() { if (Audio) Audio.PlaySubmit(); }
        public static void PlayCancel() { if (Audio) Audio.PlayCancel(); }
    }

    /// <summary>Ozdoba z jednej lub wielu klatek. Animacja zaczyna się od nowa przy każdym pokazaniu ekranu i idzie też przy zatrzymanej grze.</summary>
    internal class Ornament : MonoBehaviour
    {
        private Image image;
        private string[] names;
        private Sprite[] frames = new Sprite[0];
        private float size, perSecond, from;
        private bool loop;
        private int shown;

        public void Set(Image i, string[] n, float s, float fps, bool again) { image = i; names = n; size = s; perSecond = fps; loop = again; Restart(); }

        private void OnEnable() { if (image) Restart(); }

        private void Restart()
        {
            frames = names.Select(Art.Get).Where(s => s).ToArray();
            from = UnityEngine.Time.unscaledTime;
            shown = -1;
            image.enabled = frames.Length > 0;
            Update();
        }

        private void Update()
        {
            if (frames.Length == 0) return;
            int at = (int)((UnityEngine.Time.unscaledTime - from) * perSecond);
            at = loop ? at % frames.Length : Mathf.Min(at, frames.Length - 1);
            if (at == shown) return;
            shown = at;
            image.sprite = frames[at];
            image.rectTransform.sizeDelta = frames[at].rect.size * size;
        }
    }

    /// <summary>Drobiny wolno płyną w górę ekranu.</summary>
    internal class Drift : MonoBehaviour
    {
        private void Update()
        {
            float t = UnityEngine.Time.unscaledTime;
            transform.localScale = Vector3.one * 3.2f;
            transform.localPosition = new Vector3(Mathf.Sin(t * 0.11f) * 60, Mathf.Sin(t * 0.07f) * 90, 0);
        }
    }

    /// <summary>Jedwab za bossem lekko oddycha.</summary>
    internal class Breathe : MonoBehaviour
    {
        private void Update() => transform.localScale = Vector3.one * (1 + 0.025f * Mathf.Sin(UnityEngine.Time.unscaledTime * 1.1f));
    }
}
