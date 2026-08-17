// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics.UIRefresh;
using osu.Game.Input.Bindings;

namespace osu.Game.Overlays.Toolbar
{
    /// <summary>
    /// Anchored at the bottom of the rail. Carries a permanently-visible, slightly-elevated
    /// background so it reads as its own distinct "settings" slot, matching the reference design.
    /// </summary>
    public partial class ToolbarSettingsButton : ToolbarOverlayToggleButton
    {
        public ToolbarSettingsButton()
        {
            ButtonContent.Height *= 1.4f;
            Hotkey = GlobalAction.ToggleSettings;

            BackgroundContent.Add(new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = DesignTokens.Colour.RailElevated,
                Depth = float.MaxValue - 1,
            });
        }

        [BackgroundDependencyLoader(true)]
        private void load(SettingsOverlay settings)
        {
            StateContainer = settings;
        }
    }
}
