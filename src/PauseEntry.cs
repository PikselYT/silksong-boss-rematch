using System;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace PikselytMod
{
    /// <summary>Pozycja „Walki z bossami" w menu pauzy, widoczna tylko wtedy, gdy Hornet siedzi na ławce.</summary>
    internal static class PauseEntry
    {
        private const string BenchReturnRow = "BenchReturn"; // wiersz moda Wygoda, ma zostać drugi
        private static PauseMenuButton button;
        private static Text label;

        public static GameObject Button => button ? button.gameObject : null;

        public static void Install(Harmony harmony)
        {
            harmony.PatchAll(typeof(Pressed));
            harmony.PatchAll(typeof(PauseOpened));
            harmony.PatchAll(typeof(ButtonsLinked));
        }

        [HarmonyPatch(typeof(PauseMenuButton), nameof(PauseMenuButton.OnSubmit))]
        private static class Pressed
        {
            /// <summary>Przycisk jest kopią przycisku gry i ma jego typ, więc bez tego otworzyłby pytanie o wyjście.</summary>
            private static bool Prefix(PauseMenuButton __instance)
            {
                if (__instance != button) return true;
                if (__instance.interactable) Panel.OpenFromPause();
                return false;
            }
        }

        [HarmonyPatch(typeof(GameManager), "SetPausedState")]
        private static class PauseOpened
        {
            private static void Postfix(bool value)
            {
                if (!value) return;
                try { Show(); }
                catch (Exception e) { Log.Error("nie da się dodać walk do menu pauzy: " + e); }
            }
        }

        /// <summary>Gra łączy przyciski po otwarciu pierwszej pauzy i pomija nasz, więc łączymy je jeszcze raz po niej.</summary>
        [HarmonyPatch(typeof(MenuButtonList), nameof(MenuButtonList.SetupActive))]
        private static class ButtonsLinked
        {
            private static void Postfix(MenuButtonList __instance)
            {
                MenuScreen pause = UIManager.instance ? UIManager.instance.pauseMenuScreen : null;
                if (!button || !pause || !(__instance.transform.IsChildOf(pause.transform) || pause.transform.IsChildOf(__instance.transform))) return;
                try { Link(pause); }
                catch (Exception e) { Log.Error("pad może pomijać walki z bossami: " + e); }
            }
        }

        private static void Show()
        {
            UIManager ui = UIManager.instance;
            if (!ui || !ui.pauseMenuScreen) return;
            if (!button) Build(ui.pauseMenuScreen);
            label.text = Texts.Of(Texts.T.Mod);
            Transform row = Row(button.transform, ui.pauseMenuScreen.transform);
            row.gameObject.SetActive(Switch.On && PlayerData.instance.atBench && !Rematch.Running);
            PauseMenuButton resume = ui.pauseMenuScreen.GetComponentsInChildren<PauseMenuButton>(true).First(b => b.pauseButtonType == PauseMenuButton.PauseButtonType.Continue);
            Transform above = Row(resume.transform, ui.pauseMenuScreen.transform), bench = row.parent.Find(BenchReturnRow);
            if (bench) above = bench;
            row.SetAsLastSibling();
            row.SetSiblingIndex(above.GetSiblingIndex() + 1);
            Link(ui.pauseMenuScreen);
        }

        private static void Build(MenuScreen screen)
        {
            PauseMenuButton quit = screen.GetComponentsInChildren<PauseMenuButton>(true).First(b => b.pauseButtonType == PauseMenuButton.PauseButtonType.Quit);
            Transform row = Row(quit.transform, screen.transform);
            var workshop = new GameObject("warsztat");
            workshop.SetActive(false);
            GameObject copy = UnityEngine.Object.Instantiate(row.gameObject, workshop.transform, false);
            copy.name = "BossRematch";
            foreach (var l in copy.GetComponentsInChildren<AutoLocalizeTextUI>(true)) UnityEngine.Object.DestroyImmediate(l);
            button = copy.GetComponentInChildren<PauseMenuButton>(true);
            button.interactable = true;
            label = button.GetComponentInChildren<Text>(true);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            copy.transform.SetParent(row.parent, false);
            UnityEngine.Object.Destroy(workshop);
        }

        /// <summary>Wiersz to obiekt, który leży w tym samym rodzicu co wiersze pozostałych przycisków.</summary>
        private static Transform Row(Transform t, Transform screen)
        {
            var others = screen.GetComponentsInChildren<PauseMenuButton>(true).Where(b => b.transform != t).ToArray();
            while (t.parent && t.parent != screen && !others.Any(o => o.transform.IsChildOf(t.parent))) t = t.parent;
            return t;
        }

        /// <summary>Strzałki i pad chodzą po widocznych przyciskach w kolejności z ekranu.</summary>
        private static void Link(MenuScreen screen)
        {
            var shown = screen.GetComponentsInChildren<PauseMenuButton>(true).Where(b => Row(b.transform, screen.transform).gameObject.activeSelf)
                .OrderBy(b => Row(b.transform, screen.transform).GetSiblingIndex()).ToArray();
            for (int i = 0; i < shown.Length; i++)
            {
                Navigation n = shown[i].navigation;
                n.mode = Navigation.Mode.Explicit;
                n.selectOnUp = shown[(i + shown.Length - 1) % shown.Length];
                n.selectOnDown = shown[(i + 1) % shown.Length];
                shown[i].navigation = n;
            }
        }
    }
}
