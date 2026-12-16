using System;
using System.IO;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Forms.DefaultVisuals.V3;
using Gum.GueDeriving;
using Gum.Wireframe;
using KernSmith.Gum;
using Microsoft.Xna.Framework;
using RenderingLibrary.Graphics;

namespace Volvelle.UI;

/// <summary>
/// Manuscript colors and the MedievalSharp face used by menus.
/// </summary>
public static class UiTheme
{
    public const string FontFamily = "MedievalSharp";

    /// <summary>Dark stained wood behind the page.</summary>
    public static readonly Color Desk = new(42, 26, 16);

    /// <summary>Warm ground used behind the field placeholder.</summary>
    public static readonly Color Earth = new(86, 68, 46);

    /// <summary>Aged paper.</summary>
    public static readonly Color Parchment = new(236, 220, 184);

    /// <summary>A slightly deeper sheet, for letter tiles.</summary>
    public static readonly Color ParchmentShade = new(214, 190, 146);

    /// <summary>Iron-gall ink.</summary>
    public static readonly Color Ink = new(58, 34, 20);

    /// <summary>Softer ink for hints.</summary>
    public static readonly Color FadedInk = new(112, 78, 46);

    /// <summary>Rubric red, the color manuscripts use for titles.</summary>
    public static readonly Color Rubric = new(128, 36, 28);

    /// <summary>Fill used while a button is selected or under the cursor.</summary>
    public static readonly Color Selected = new(186, 122, 40);

    /// <summary>A deeper gold while the button is held.</summary>
    public static readonly Color SelectedPressed = new(146, 90, 28);

    public static void RegisterFont()
    {
        if (CustomSetPropertyOnRenderable.InMemoryFontCreator is not KernSmithFontCreator)
        {
            throw new InvalidOperationException("KernSmith is not initialized, so MedievalSharp cannot be loaded.");
        }

        string path = Path.Combine(AppContext.BaseDirectory, "Content", "fonts", "MedievalSharp.ttf");
        KernSmithFontCreator.RegisterFont(FontFamily, File.ReadAllBytes(path), null, 0);
        TextRuntime.DefaultFont = FontFamily;
    }

    public static TextRuntime Label(string text, int fontSize, Color color)
    {
        return new TextRuntime
        {
            Text = text,
            Font = FontFamily,
            FontSize = fontSize,
            Red = color.R,
            Green = color.G,
            Blue = color.B,
            Width = 0,
            WidthUnits = DimensionUnitType.RelativeToChildren,
            Height = 0,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    public static void StyleManuscript(CircleRuntime circle)
    {
        circle.IsFilled = true;
        circle.FillColor = Parchment;
        circle.StrokeWidth = 6;
        circle.StrokeColor = Ink;
    }

    public static void StyleButton(Button button, Color background, Color foreground, int fontSize)
    {
        var visual = (ButtonVisual)button.Visual;
        visual.TextInstance.Font = FontFamily;
        visual.TextInstance.FontSize = fontSize;
        visual.TextInstance.HorizontalAlignment = HorizontalAlignment.Center;
        visual.TextInstance.VerticalAlignment = VerticalAlignment.Center;
        visual.FocusedIndicatorColor = Ink;

        visual.States.Enabled.Apply = () => Paint(visual, background, foreground, false);
        visual.States.Highlighted.Apply = () => Paint(visual, Selected, Ink, false);
        visual.States.Focused.Apply = () => Paint(visual, Selected, Ink, true);
        visual.States.HighlightedFocused.Apply = () => Paint(visual, Selected, Ink, true);
        visual.States.Pushed.Apply = () => Paint(visual, SelectedPressed, Parchment, true);

        visual.BackgroundColor = background;
        visual.ForegroundColor = foreground;
        button.UpdateState();
    }

    private static void Paint(ButtonVisual visual, Color background, Color foreground, bool focused)
    {
        visual.Background.Color = background;
        visual.TextInstance.Color = foreground;
        visual.FocusedIndicator.Visible = focused;
        visual.FocusedIndicator.Color = Ink;
    }
}
