// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Effects;
using osu.Framework.Graphics.Shapes;
using osuTK.Graphics;

namespace osu.Game.Graphics.UIRefresh
{
    /// <summary>
    /// A softly-elevated rounded card surface, used as the base building block for dashboard-style
    /// content (the "cards" described in the UI refresh visual direction): a rounded rectangle with
    /// a thin low-contrast border, a subtle drop shadow, and a faint inner highlight along the top
    /// edge to suggest gentle depth without heavy gradients or glass effects.
    /// </summary>
    public partial class RefreshedPanel : Container
    {
        protected override Container<Drawable> Content => content;
        private readonly Container content;

        private readonly Box background;
        private readonly Box innerHighlight;

        /// <summary>
        /// The background fill colour of this panel. Defaults to <see cref="DesignTokens.Colour.Surface"/>.
        /// </summary>
        public Color4 BackgroundColour
        {
            get => background.Colour;
            set => background.Colour = value;
        }

        public RefreshedPanel(float cornerRadius = DesignTokens.Radius.Large)
        {
            CornerRadius = cornerRadius;
            Masking = true;
            EdgeEffect = new EdgeEffectParameters
            {
                Type = EdgeEffectType.Shadow,
                Colour = Color4.Black.Opacity(0.08f),
                Radius = 12,
                Offset = new osuTK.Vector2(0, 2),
            };

            BorderThickness = 1.5f;
            BorderColour = DesignTokens.Colour.Border;

            InternalChildren = new Drawable[]
            {
                background = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = DesignTokens.Colour.Surface,
                },
                innerHighlight = new Box
                {
                    RelativeSizeAxes = Axes.X,
                    Height = 1,
                    Colour = Color4.White.Opacity(0.35f),
                },
                content = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                },
            };
        }
    }
}
