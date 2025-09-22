using MudBlazor;

namespace UWContractManager.Components.Services;

public class ThemeService
{
  public static MudTheme LightTheme { get; } = new MudTheme()
  {
    PaletteLight = new PaletteLight()
    {
      Primary = "#1E6A93", // Primary Color (Deep Blue)
      Secondary = "#A1B5C1", // Secondary Color (Muted Greyish-Blue)
      Tertiary = "#86A850", // Accent Color (Muted Green)
      Background = "#F6E9D8", // Background Color (Warm Tone)
      TextPrimary = "#333333", // Primary Text Color
      TextSecondary = "#666666", // Secondary Text Color (Darker Grey)
      AppbarBackground = "#1E6A93", // App Bar Background Color (Same as Primary)
      DrawerBackground = "#A1B5C1", // Drawer Background Color (Same as Secondary)
      ActionDefault = "#93501e", // Default Action Color (Earthy Brown)
      TableHover = "#B36A3E", // Hover Action Color (Lighter Brown)
      Info = "#506aa8", // Info Color (Cool Blue)
      Success = "#63931e", // Success Color (Darker Green)
      Warning = "#a85093", // Warning Color (Muted Pink)
      Error = "#D32F2F", // Error Color (Red)
      Divider = "#BDBDBD", // Divider Color (Light Grey)
      TextDisabled = "#E0E0E0" // Disabled Element Color (Very Light Grey)
    },
    Typography = new Typography()
    {
      Default = new Default
      {
        FontFamily = new[] { "Inter", "sans-serif" }, // Applying the same font
        FontSize = "1rem",
        LineHeight = 1.6,
      },
      H1 = new H1
      {
        FontSize = "1.75rem",
        FontWeight = 600
      },
      Button = new Button
      {
        FontFamily = new[] { "Inter", "sans-serif" }, // Font optimized for screen readability
        FontSize = "1.125rem", // Slightly larger font size
        FontWeight = 700, // Bolder text
        LetterSpacing = "0.05em"
      }
    }
  };

  public static MudTheme DarkTheme { get; } = new MudTheme()
  {
    PaletteDark = new PaletteDark()
    {
      Primary = "#1E6A93", // Same Deep Blue as in Light Mode
      Secondary = "#3A4E5E", // Deeper version of the Secondary Color for better contrast in dark mode
      Tertiary = "#6B8E3D", // Darker, more muted green to complement the Tertiary color
      Background = "#2B2B2B", // Dark gray background for better legibility
      Surface = "#1F1F1F", // Very dark background for card surfaces or containers
      AppbarBackground = "#0F3C53", // Very dark version of your Primary for the AppBar
      DrawerBackground = "#3A4E5E", // Darker drawer background, keeping the bluish tone
      TextPrimary = "#E0E0E0", // Light gray text for primary content
      TextSecondary = "#B0B0B0", // Muted light gray for secondary text
      ActionDefault = "#93501E", // Same Earthy Brown, as it contrasts well against dark backgrounds
      TableHover = "#B36A3E", // Hover Action Color (Lighter Brown)
      Info = "#6897BB", // Lighter version of Cool Blue to maintain contrast
      Success = "#88C766", // Lighter Dark Green for Success messages
      Warning = "#C7669B", // More vibrant Pink to pop against dark backgrounds
      Error = "#D9534F", // Classic Error red for warning/error messages
      Divider = "#4F4F4F", // Divider Color (Dark Grey)
      TextDisabled = "#5C5C5C", // Disabled Element Color (Muted Dark Grey)
      OverlayDark = "#00000080", // Overlay Color (Semi-transparent Black)
    },
    Typography = new Typography()
    {
      Default = new Default
      {
        FontFamily = new[] { "Inter", "sans-serif" }, // Applying the same font
        FontSize = "1rem",
        LineHeight = 1.6,
      },
      H1 = new H1
      {
        FontSize = "1.75rem",
        FontWeight = 600
      },
      Button = new Button
      {
        FontFamily = new[] { "Inter", "sans-serif" }, // Font optimized for screen readability
        FontSize = "1.125rem", // Slightly larger font size
        FontWeight = 700, // Bolder text
        LetterSpacing = "0.05em"
      }
    }
  };
}
