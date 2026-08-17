// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Extensions.Color4Extensions;
using osuTK.Graphics;

namespace osu.Game.Graphics.UIRefresh
{
    /// <summary>
    /// Centralised colour, corner-radius, and spacing tokens for the custom "UI Refresh" visual
    /// direction (dark navigation rail, light contextual surfaces, muted monochrome palette with
    /// a soft mint accent) applied to the non-gameplay application shell.
    /// </summary>
    /// <remarks>
    /// This intentionally does not extend or modify <see cref="OsuColour"/> or <see cref="osu.Game.Overlays.OverlayColourProvider"/>:
    /// <see cref="OsuColour"/> also carries gameplay-semantic lookups (hit results, rank colours, star-difficulty
    /// spectrum) that must stay untouched, and <see cref="osu.Game.Overlays.OverlayColourProvider"/> is a per-overlay hue ramp,
    /// not a set of app-wide shell constants. See CUSTOM_UI.md for the rationale.
    /// </remarks>
    public static class DesignTokens
    {
        public static class Colour
        {
            /// <summary>
            /// The outermost application canvas colour, visible behind floating surfaces.
            /// </summary>
            public static readonly Color4 Canvas = Color4Extensions.FromHex(@"DADDDA");

            /// <summary>
            /// The default surface colour for primary content panels and cards.
            /// </summary>
            public static readonly Color4 Surface = Color4Extensions.FromHex(@"ECEEEC");

            /// <summary>
            /// A slightly brighter surface used for elevated content sitting above <see cref="Surface"/>.
            /// </summary>
            public static readonly Color4 SurfaceElevated = Color4Extensions.FromHex(@"F3F4F2");

            /// <summary>
            /// The deep charcoal surface used by the global navigation rail.
            /// </summary>
            public static readonly Color4 Rail = Color4Extensions.FromHex(@"202124");

            /// <summary>
            /// A lighter charcoal used for hover/selected states within the navigation rail.
            /// </summary>
            public static readonly Color4 RailElevated = Color4Extensions.FromHex(@"2B2C30");

            public static readonly Color4 TextPrimary = Color4Extensions.FromHex(@"1B1C1E");
            public static readonly Color4 TextSecondary = Color4Extensions.FromHex(@"777C79");

            /// <summary>
            /// Text/icon colour for use directly on top of <see cref="Rail"/>/<see cref="RailElevated"/>.
            /// </summary>
            public static readonly Color4 TextOnRail = Color4Extensions.FromHex(@"E4E6E4");
            public static readonly Color4 TextOnRailMuted = Color4Extensions.FromHex(@"8A8D91");

            public static readonly Color4 Border = Color4Extensions.FromHex(@"C8CCC9");
            public static readonly Color4 BorderOnRail = Color4Extensions.FromHex(@"38393D");

            /// <summary>
            /// Soft desaturated mint used for subtle highlight fills (e.g. selected-row tint).
            /// </summary>
            public static readonly Color4 AccentSoft = Color4Extensions.FromHex(@"B6D8D0");

            /// <summary>
            /// The stronger mint/aqua accent used for primary actions and active indicators.
            /// </summary>
            public static readonly Color4 Accent = Color4Extensions.FromHex(@"82C6B6");
        }

        /// <summary>
        /// Corner-radius scale. These are new named tiers for shell-level chrome only, and do not
        /// replace existing public radius constants used as cross-file contracts elsewhere in the
        /// codebase (e.g. <c>ShearedButton.CORNER_RADIUS</c>), which are intentionally left as-is.
        /// </summary>
        public static class Radius
        {
            public const float Small = 10;
            public const float Medium = 14;
            public const float Large = 18;
            public const float XLarge = 24;
        }

        /// <summary>
        /// Spacing scale, in local pixels, on a 4px increment.
        /// </summary>
        public static class Spacing
        {
            public const float XXS = 4;
            public const float XS = 8;
            public const float S = 12;
            public const float M = 16;
            public const float L = 24;
            public const float XL = 32;
            public const float XXL = 48;
        }
    }
}
