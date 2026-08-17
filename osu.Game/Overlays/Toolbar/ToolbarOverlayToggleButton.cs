// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

#nullable disable

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics.UIRefresh;

namespace osu.Game.Overlays.Toolbar
{
    public partial class ToolbarOverlayToggleButton : ToolbarButton
    {
        private Box stateBackground;
        private Box selectionMarker;

        private OverlayContainer stateContainer;

        private readonly Bindable<Visibility> overlayState = new Bindable<Visibility>();

        public OverlayContainer StateContainer
        {
            get => stateContainer;
            set
            {
                stateContainer = value;

                overlayState.UnbindBindings();

                if (stateContainer != null)
                {
                    Action = stateContainer.ToggleVisibility;
                    overlayState.BindTo(stateContainer.State);
                }

                if (stateContainer is INamedOverlayComponent named)
                {
                    TooltipMain = named.Title;
                    TooltipSub = named.Description;
                    SetIcon(named.Icon);
                }
            }
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            BackgroundContent.Add(stateBackground = new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = DesignTokens.Colour.RailElevated,
                Depth = float.MaxValue,
                Alpha = 0,
            });

            BackgroundContent.Add(selectionMarker = new Box
            {
                RelativeSizeAxes = Axes.Y,
                Width = 3,
                Colour = DesignTokens.Colour.Accent,
                Depth = float.MinValue,
                Alpha = 0,
            });

            overlayState.ValueChanged += stateChanged;
        }

        private void stateChanged(ValueChangedEvent<Visibility> state)
        {
            switch (state.NewValue)
            {
                case Visibility.Hidden:
                    stateBackground.FadeOut(200, Easing.OutQuint);
                    selectionMarker.FadeOut(200, Easing.OutQuint);
                    break;

                case Visibility.Visible:
                    stateBackground.FadeIn(200, Easing.OutQuint);
                    selectionMarker.FadeIn(200, Easing.OutQuint);
                    break;
            }
        }
    }
}
