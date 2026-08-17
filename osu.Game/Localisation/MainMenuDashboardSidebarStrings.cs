// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;

namespace osu.Game.Localisation
{
    public static class MainMenuDashboardSidebarStrings
    {
        private const string prefix = @"osu.Game.Resources.Localisation.MainMenuDashboardSidebar";

        /// <summary>
        /// "Notifications"
        /// </summary>
        public static LocalisableString Notifications => new TranslatableString(getKey(@"notifications"), @"Notifications");

        /// <summary>
        /// "Guest"
        /// </summary>
        public static LocalisableString GuestUsername => new TranslatableString(getKey(@"guest_username"), @"Guest");

        /// <summary>
        /// "Not signed in - click to log in"
        /// </summary>
        public static LocalisableString NotSignedIn => new TranslatableString(getKey(@"not_signed_in"), @"Not signed in - click to log in");

        /// <summary>
        /// "Signed in"
        /// </summary>
        public static LocalisableString SignedInStatus => new TranslatableString(getKey(@"signed_in_status"), @"Signed in");

        /// <summary>
        /// "osu!supporter"
        /// </summary>
        public static LocalisableString SupporterStatus => new TranslatableString(getKey(@"supporter_status"), @"osu!supporter");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
