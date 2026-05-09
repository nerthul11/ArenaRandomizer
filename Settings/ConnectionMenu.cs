using System;
using ArenaRandomizer.Manager;
using MenuChanger;
using MenuChanger.Extensions;
using MenuChanger.MenuElements;
using MenuChanger.MenuPanels;
using RandomizerMod.Menu;
using UnityEngine;

namespace ArenaRandomizer.Settings
{
    public class ConnectionMenu 
    {
        // Top-level definitions
        internal static ConnectionMenu Instance { get; private set; }
        private readonly SmallButton pageRootButton;

        // Menu page and elements
        private readonly MenuPage rootPage;
        private MenuElementFactory<ArenaSettings> topLevelElementFactory;
        public static void Hook()
        {
            RandomizerMenuAPI.AddMenuPage(ConstructMenu, HandleButton);
            MenuChangerMod.OnExitMainMenu += () => Instance = null;
        }

        private static bool HandleButton(MenuPage landingPage, out SmallButton button)
        {
            button = Instance.pageRootButton;
            button.Text.color = ArenaManager.Settings.Enabled ? Colors.TRUE_COLOR : Colors.DEFAULT_COLOR;
            return true;
        }

        private static void ConstructMenu(MenuPage connectionPage)
        {
            Instance = new(connectionPage);
        }

        private ConnectionMenu(MenuPage connectionPage)
        {
            // Define connection page
            rootPage = new MenuPage("accessPage", connectionPage);
            
            topLevelElementFactory = new(rootPage, ArenaManager.Settings);
            VerticalItemPanel topLevelPanel = new(rootPage, new Vector2(0, 400), 60, true, topLevelElementFactory.Elements); 
            topLevelElementFactory.ElementLookup[nameof(ArenaSettings.Enabled)].SelfChanged += EnableSwitch;
            topLevelPanel.ResetNavigation();
            topLevelPanel.SymSetNeighbor(Neighbor.Down, rootPage.backButton);
            topLevelPanel.SymSetNeighbor(Neighbor.Up, rootPage.backButton);
            pageRootButton = new SmallButton(connectionPage, "Arena Randomizer");
            pageRootButton.AddHideAndShowEvent(connectionPage, rootPage);
        }
        // Define parameter changes
        private void EnableSwitch(IValueElement obj)
        {
            pageRootButton.Text.color = ArenaManager.Settings.Enabled ? Colors.TRUE_COLOR : Colors.DEFAULT_COLOR;
        }

        private void SetButtonColor(SmallButton target, Func<bool> condition)
        {
            target.Parent.BeforeShow += () =>
            {
                target.Text.color = condition() ? Colors.TRUE_COLOR : Colors.FALSE_COLOR;
            };
        }

        // Apply proxy settings
        public void Disable()
        {
            IValueElement elem = topLevelElementFactory.ElementLookup[nameof(ArenaSettings.Enabled)];
            elem.SetValue(false);
        }

        public void Apply(ArenaSettings settings)
        {
            topLevelElementFactory.SetMenuValues(settings);
        }
    }
}