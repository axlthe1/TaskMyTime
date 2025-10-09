using MudBlazor;

namespace TaskMyTime.Models;

public class Theme
{
    private static Theme _theme;

    public static Theme Current
    {
        get
        {
            if (_theme == null)
                _theme = new Theme();
            return _theme;
        }
    }

    public Theme()
    {
        this.MudTheme = new()
        {
            PaletteLight = _lightPalette,
            PaletteDark = _darkPalette,
            Typography = _typography,
            LayoutProperties = new LayoutProperties()
        };

    }
    public MudTheme MudTheme { get; set; }


    private PaletteLight _lightPalette = new()
    {


        /*Black = "#110e2d",
		AppbarText = "#424242",
		AppbarBackground = "rgba(255,255,255,0.8)",
		DrawerBackground = "#ffffff",
		GrayLight = "#e8e8e8",
		GrayLighter = "#f9f9f9",*/
    };

    private readonly PaletteDark _darkPalette = new()
    {
        /*Primary = "#7e6fff",
		Surface = "#1e1e2d",
		Background = "#1a1a27",
		BackgroundGray = "#151521",
		AppbarText = "#92929f",
		AppbarBackground = "rgba(26,26,39,0.8)",
		DrawerBackground = "#1a1a27",
		ActionDefault = "#74718e",
		ActionDisabled = "#9999994d",
		ActionDisabledBackground = "#605f6d4d",
		TextPrimary = "#b2b0bf",
		TextSecondary = "#92929f",
		TextDisabled = "#ffffff33",
		DrawerIcon = "#92929f",
		DrawerText = "#92929f",
		GrayLight = "#2a2833",
		GrayLighter = "#1e1e2d",
		Info = "#4a86ff",
		Success = "#3dcb6c",
		Warning = "#ffb545",
		Error = "#ff3f5f",
		LinesDefault = "#33323e",
		TableLines = "#33323e",
		Divider = "#292838",
		OverlayLight = "#1e1e2d80",*/
    };
    private Typography _typography = new()
    {
        Default = new DefaultTypography()
        {
            FontSize = "0.8rem" // più piccolo del default
        },
        Body1 = new Body1Typography
        {
            FontSize = "0.8rem"
        },
        Button = new ButtonTypography
        {
            FontSize = "0.8rem"
        },
        Body2 = new Body2Typography
        {
            FontSize = "0.8rem"
        },
        Caption = new CaptionTypography
        {
            FontSize = "0.85rem"
        },
        Subtitle1 = new Subtitle1Typography
        {
            FontSize = "0.75rem"
        },
        H1 = new H1Typography
        {
            FontSize = "0.9rem"
        },
        H2 = new H2Typography
        {
            FontSize = "0.85rem"
        },
        H3 = new H3Typography
        {
            FontSize = "0.83rem"
        },
        H4 = new H4Typography
        {
            FontSize = "0.82rem"
        },
        H5 = new H5Typography
        {
            FontSize = "0.81rem"
        },
        H6 = new H6Typography
        {
            FontSize = "0.815rem"
        },
        Overline = new OverlineTypography
        {
            FontSize = "0.7rem"
        },
        Subtitle2 = new Subtitle2Typography
        {
            FontSize = "0.75rem"
        }
    };


}