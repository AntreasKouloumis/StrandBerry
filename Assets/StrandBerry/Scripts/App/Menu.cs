using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>The menu button in the top right corner of every page of a game, and the menu it opens. The menu lies over the page, so the page below stays as it is and the clock waits.</summary>
    public sealed partial class Game
    {
        /// <summary>Height of the strip at the top of a page for the clock and the menu button.</summary>
        const float Bar = 48;
        VisualElement menu;

        void MenuButton()
        {
            var b = column.Button("burger", OpenMenu);
            b.style.top = safeTop + 8;
            for (int k = 0; k < 3; k++) b.Box("burgerLine");
        }

        void CloseMenu() { menu?.RemoveFromHierarchy(); menu = null; }

        VisualElement Sheet()
        {
            CloseMenu();
            menu = root.Box("menu " + (Texts.Greek ? "greek" : "latin"));
            menu.pickingMode = PickingMode.Position;
            var card = menu.Box("menuCard");
            card.style.marginTop = safeTop + 56; card.style.marginBottom = safeBottom + 12;
            return card;
        }

        void OpenMenu()
        {
            sounds.Play("tick");
            var p = Sheet();
            // A tap beside the card closes the menu too.
            menu.RegisterCallback<PointerDownEvent>(e => { if (e.target == menu) CloseMenu(); });
            p.Text(T("menu"), "big h1 middle");
            Settings(p, () =>
            {
                // A small game would start again from the beginning, so there the new language comes with the next page.
                if (step != Step.Play) rebuild();
                OpenMenu();
            }, MenuRules);
            p.Button("go", CloseMenu, T("carryOn"));
            p.Button("", () => { bool bots = match.Practice; CloseMenu(); NewGame(bots); }, T("restart"));
            p.Button("dark", () => { CloseMenu(); Home(); }, T("quit"));
            p.Text(T("quitInfo"), "middle menuInfo");
        }

        void MenuRules()
        {
            var p = Sheet();
            var scroll = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, verticalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("menuScroll");
            p.Add(scroll);
            RulesList(scroll.contentContainer);
            p.Button("go", OpenMenu, T("back"));
        }

        /// <summary>The four small buttons on the start page and in the menu.</summary>
        void Settings(VisualElement on, Action changed, Action rules)
        {
            void Changed() { SaveSettings(); changed(); }
            var set = on.Box("grid");
            set.Button("setting", () => { timer = !timer; Changed(); }, timer ? T("timerOn", Balance.TurnSeconds) : T("timerOff"));
            // One button, three steps: everything, no music, silence.
            set.Button("setting", () =>
            {
                if (sounds.On && music.On) music.On = false;
                else if (sounds.On) sounds.On = false;
                else sounds.On = music.On = true;
                sounds.Play("good");
                Changed();
            }, T(!sounds.On ? "soundOff" : music.On ? "soundOn" : "musicOff"));
            set.Button("setting", rules, T("rules"));
            set.Button("setting other", () => { Texts.Greek = !Texts.Greek; Changed(); }, T("language"));
        }

        /// <summary>Two cards in a row, so all rules fit on one screen.</summary>
        static void RulesList(VisualElement p)
        {
            int lang = Texts.Greek ? 1 : 0;
            var grid = p.Box("grid rules");
            foreach (var (art, title, line) in Texts.Rules)
            {
                var c = grid.Box("rule rule" + grid.childCount);
                var row = c.Box("ruleArt");
                // A short word is a sign between the pictures.
                foreach (var a in art) if (a.Length < 3) row.Text(a, "big ruleSign"); else row.Picture(a, a.StartsWith("fruit_") ? "ruleFruit" : "rulePic");
                c.Text(title[lang], "big ruleTitle middle");
                c.Text(line[lang], "ruleLine middle");
            }
        }
    }
}
