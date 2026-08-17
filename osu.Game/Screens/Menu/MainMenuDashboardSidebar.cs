// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Effects;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UIRefresh;
using osu.Game.Localisation;
using osu.Game.Online.API;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Overlays;
using osu.Game.Users.Drawables;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.Menu
{
    /// <summary>
    /// The light, contextual sidebar shown alongside the main menu, translating the reference
    /// design's second ("contextual") panel into osu!lazer's existing main-menu data: a summary
    /// of the current user, and a shortcut into notifications. All data shown here is already
    /// exposed elsewhere in the client (profile overlay, toolbar notification badge) - no new
    /// requests are issued by this component.
    /// </summary>
    public partial class MainMenuDashboardSidebar : CompositeDrawable
    {
        public const float WIDTH = 240;

        [Resolved]
        private IAPIProvider api { get; set; } = null!;

        [Resolved]
        private INotificationOverlay notifications { get; set; } = null!;

        [Resolved(canBeNull: true)]
        private LoginOverlay? login { get; set; }

        private readonly IBindable<APIUser> localUser = new Bindable<APIUser>();
        private readonly IBindable<int> unreadCount = new BindableInt();

        private OsuSpriteText usernameText = null!;
        private OsuSpriteText statusText = null!;
        private UpdateableAvatar avatar = null!;
        private OsuSpriteText notificationCountText = null!;
        private ClickableCard notificationsCard = null!;

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Y;
            Width = WIDTH;
            Padding = new MarginPadding
            {
                Vertical = DesignTokens.Spacing.XL,
                Horizontal = DesignTokens.Spacing.M,
            };

            InternalChildren = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = DesignTokens.Colour.SurfaceElevated.Opacity(0.92f),
                },
                new Box
                {
                    RelativeSizeAxes = Axes.Y,
                    Width = 1,
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Colour = DesignTokens.Colour.Border,
                },
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Vertical,
                    Spacing = new Vector2(0, DesignTokens.Spacing.M),
                    Children = new Drawable[]
                    {
                        createProfileCard(),
                        notificationsCard = createNotificationsCard(),
                    }
                }
            };
        }

        private RefreshedPanel createProfileCard()
        {
            var card = new RefreshedPanel(DesignTokens.Radius.Large)
            {
                RelativeSizeAxes = Axes.X,
                Height = 88,
            };

            card.Add(new FillFlowContainer
            {
                RelativeSizeAxes = Axes.Both,
                Padding = new MarginPadding(DesignTokens.Spacing.S),
                Direction = FillDirection.Horizontal,
                Spacing = new Vector2(DesignTokens.Spacing.S, 0),
                Children = new Drawable[]
                {
                    new Container
                    {
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        Size = new Vector2(56),
                        Masking = true,
                        CornerRadius = DesignTokens.Radius.Medium,
                        EdgeEffect = new EdgeEffectParameters
                        {
                            Type = EdgeEffectType.Shadow,
                            Colour = Color4.Black.Opacity(0.12f),
                            Radius = 6,
                        },
                        Child = avatar = new UpdateableAvatar
                        {
                            RelativeSizeAxes = Axes.Both,
                        },
                    },
                    new FillFlowContainer
                    {
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        AutoSizeAxes = Axes.Both,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, 2),
                        Children = new Drawable[]
                        {
                            usernameText = new OsuSpriteText
                            {
                                Font = OsuFont.Style.Heading2,
                                Colour = DesignTokens.Colour.TextPrimary,
                            },
                            statusText = new OsuSpriteText
                            {
                                Font = OsuFont.Style.Caption1,
                                Colour = DesignTokens.Colour.TextSecondary,
                            },
                        }
                    }
                }
            });

            return card;
        }

        private ClickableCard createNotificationsCard()
        {
            var card = new ClickableCard(DesignTokens.Radius.Medium)
            {
                RelativeSizeAxes = Axes.X,
                Height = 56,
                Action = () => (notifications as NotificationOverlay)?.ToggleVisibility(),
            };

            card.Add(new GridContainer
            {
                RelativeSizeAxes = Axes.Both,
                Padding = new MarginPadding { Horizontal = DesignTokens.Spacing.M },
                ColumnDimensions = new[]
                {
                    new Dimension(),
                    new Dimension(GridSizeMode.AutoSize),
                },
                Content = new[]
                {
                    new Drawable[]
                    {
                        new OsuSpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Text = MainMenuDashboardSidebarStrings.Notifications,
                            Font = OsuFont.Style.Body,
                            Colour = DesignTokens.Colour.TextPrimary,
                        },
                        notificationCountText = new OsuSpriteText
                        {
                            Anchor = Anchor.CentreRight,
                            Origin = Anchor.CentreRight,
                            Font = OsuFont.Style.Body.With(weight: FontWeight.SemiBold),
                            Colour = DesignTokens.Colour.Accent,
                        },
                    }
                }
            });

            return card;
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            localUser.BindTo(api.LocalUser);
            localUser.BindValueChanged(userChanged, true);

            unreadCount.BindTo(notifications.UnreadCount);
            unreadCount.BindValueChanged(count => notificationCountText.Text = count.NewValue > 0 ? count.NewValue.ToString("#,0") : string.Empty, true);
        }

        private void userChanged(ValueChangedEvent<APIUser> user)
        {
            avatar.User = user.NewValue;

            if (!api.IsLoggedIn)
            {
                usernameText.Text = MainMenuDashboardSidebarStrings.GuestUsername;
                statusText.Text = MainMenuDashboardSidebarStrings.NotSignedIn;
            }
            else
            {
                usernameText.Text = user.NewValue.Username;
                statusText.Text = user.NewValue.IsSupporter
                    ? MainMenuDashboardSidebarStrings.SupporterStatus
                    : MainMenuDashboardSidebarStrings.SignedInStatus;
            }
        }

        protected override bool OnClick(ClickEvent e)
        {
            if (!api.IsLoggedIn)
                login?.Show();

            return true;
        }

        /// <summary>
        /// A <see cref="RefreshedPanel"/> that also acts as a clickable button, used for sidebar
        /// rows that navigate somewhere (as opposed to the purely informational profile card).
        /// </summary>
        private partial class ClickableCard : RefreshedPanel
        {
            public Action? Action;

            private readonly Box hoverBox;

            public ClickableCard(float cornerRadius)
                : base(cornerRadius)
            {
                AddInternal(hoverBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Color4.Black.Opacity(0.04f),
                    Alpha = 0,
                    Depth = float.MinValue,
                });
            }

            protected override bool OnClick(ClickEvent e)
            {
                Action?.Invoke();
                return true;
            }

            protected override bool OnHover(HoverEvent e)
            {
                hoverBox.FadeIn(150, Easing.OutQuint);
                return true;
            }

            protected override void OnHoverLost(HoverLostEvent e)
            {
                hoverBox.FadeOut(150, Easing.OutQuint);
            }
        }
    }
}
