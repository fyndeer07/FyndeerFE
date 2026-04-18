using MudBlazor;

namespace Fyndeer.App.Theme;

public static class FyndeerTheme
{
    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = Colors.PrimaryBlue,
            PrimaryDarken = Colors.BlueDark,
            PrimaryLighten = Colors.BlueLight,
            Secondary = Colors.CommunityGreen,
            SecondaryDarken = Colors.GreenDark,
            SecondaryLighten = Colors.GreenLight,
            Background = Colors.SurfaceGray,
            Surface = Colors.White,
            AppbarBackground = Colors.White,
            AppbarText = Colors.TextPrimary,
            DrawerBackground = Colors.White,
            DrawerText = Colors.TextPrimary,
            Error = Colors.ErrorRed,
            TextPrimary = Colors.TextPrimary,
            TextSecondary = Colors.TextSecondary,
            Divider = Colors.Border,
            LinesDefault = Colors.Border,
            LinesInputs = Colors.Border,
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["Inter", "system-ui", "sans-serif"],
                FontSize = "14px",
                FontWeight = "400",
                LineHeight = "1.6",
                LetterSpacing = "0",
            },
            H1 = new H1Typography { FontSize = "24px", FontWeight = "500", LineHeight = "1.3" },
            H2 = new H2Typography { FontSize = "22px", FontWeight = "500", LineHeight = "1.3" },
            H3 = new H3Typography { FontSize = "20px", FontWeight = "500", LineHeight = "1.4" },
            H4 = new H4Typography { FontSize = "18px", FontWeight = "500", LineHeight = "1.4" },
            H5 = new H5Typography { FontSize = "15px", FontWeight = "500", LineHeight = "1.5" },
            H6 = new H6Typography { FontSize = "14px", FontWeight = "500", LineHeight = "1.5" },
            Button = new ButtonTypography
            {
                FontSize = "14px",
                FontWeight = "500",
                TextTransform = "none",
                LetterSpacing = "0",
            },
        },
        Shadows = new Shadow
        {
            Elevation = Enumerable.Repeat("none", 26).ToArray(),
        },
        ZIndex = new ZIndex { AppBar = 1100, Drawer = 1200 },
    };

    public static class Colors
    {
        public const string PrimaryBlue = "#185FA5";
        public const string BlueLight = "#E6F1FB";
        public const string BlueDark = "#0C447C";
        public const string BlueMid = "#B5D4F4";
        public const string CommunityGreen = "#1D9E75";
        public const string GreenDark = "#0F6E56";
        public const string GreenLight = "#E1F5EE";
        public const string Amber = "#EF9F27";
        public const string AmberLight = "#FAEEDA";
        public const string SurfaceGray = "#F5F5F5";
        public const string White = "#FFFFFF";
        public const string Border = "#DDDDDD";
        public const string TextPrimary = "#222222";
        public const string TextSecondary = "#666666";
        public const string TextTertiary = "#999999";
        public const string ErrorRed = "#E24B4A";
        public const string PurpleLight = "#EEEDFE";
        public const string RedLight = "#FCEBEB";
    }

    public static class AvatarColors
    {
        public const string ImmigrationAttorney = Colors.BlueLight;
        public const string CpaAccountant = Colors.GreenLight;
        public const string Realtor = Colors.AmberLight;
        public const string PrimaryCareDoctor = Colors.RedLight;
        public const string HomeServices = Colors.PurpleLight;

        public static string ForCategory(string categoryId) => categoryId switch
        {
            "immigration-attorney" => ImmigrationAttorney,
            "cpa-accountant" => CpaAccountant,
            "realtor" => Realtor,
            "primary-care-doctor" => PrimaryCareDoctor,
            "home-services" => HomeServices,
            _ => Colors.SurfaceGray,
        };
    }
}
