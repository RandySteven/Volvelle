using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Forms.DefaultVisuals.V3;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using MonoGameLibrary;
using RenderingLibrary.Graphics;
using Gum.Forms.Input;

namespace Volvelle.UI.MainMenu;

public sealed class MainMenuUi
{
    private static readonly Color Background = new(168, 132, 112);
    private static readonly Color CircleFill = new(232, 198, 204);
    private static readonly Color MenuHighlight = new(255, 236, 230, 90);

    private Panel _root;
    private Panel _menuPanel;
    private Panel _settingsPanel;
    private TextRuntime _statusText;
    private Button _newGameButton;
    private Button _settingsBackButton;

    public event System.Action NewGameRequested;
    public event System.Action LoadGameRequested;
    public event System.Action ExitRequested;

    public static Color ClearColor => Background;

    public void Show()
    {
        Core.GumUI.Root.Children.Clear();

        _root = new Panel();
        _root.Dock(Dock.Fill);
        _root.AddToRoot();

        BuildMenu();
        BuildSettings();
        ShowMenu();
    }

    public void SetStatus(string message)
    {
        if (_statusText != null)
        {
            _statusText.Text = message ?? string.Empty;
            _statusText.Visible = !string.IsNullOrEmpty(_statusText.Text);
        }
    }

    public bool HandleEscape()
    {
        if (_settingsPanel != null && _settingsPanel.IsVisible)
        {
            ShowMenu();
            return true;
        }

        return false;
    }

    private void BuildMenu()
    {
        FrameworkElement.DownKeyCombos.Add(new KeyCombo { PushedKey = Keys.Down });
        FrameworkElement.UpKeyCombos.Add(new KeyCombo { PushedKey = Keys.Up });

        _menuPanel = new Panel();
        _menuPanel.Dock(Dock.Fill);
        _root.AddChild(_menuPanel);

        var circle = new CircleRuntime();
        circle.Anchor(Anchor.Center);
        circle.Width = 420;
        circle.Height = 420;
        circle.IsFilled = true;
        circle.FillColor = CircleFill;
        circle.StrokeWidth = 0;
        _menuPanel.AddChild(circle);

        var title = CreateLabel("Volvelle", 48);
        title.Anchor(Anchor.Center);
        title.Y = -78;
        _menuPanel.AddChild(title);

        _newGameButton = CreateMenuButton("New Game", 8);
        _newGameButton.Click += (_, _) => NewGameRequested?.Invoke();
        _menuPanel.AddChild(_newGameButton);

        var loadGameButton = CreateMenuButton("Load Game", 44);
        loadGameButton.Click += (_, _) =>
        {
            SetStatus("No save found");
            LoadGameRequested?.Invoke();
        };
        _menuPanel.AddChild(loadGameButton);

        var settingsButton = CreateMenuButton("Setting", 80);
        settingsButton.Click += (_, _) => ShowSettings();
        _menuPanel.AddChild(settingsButton);

        var exitButton = CreateMenuButton("Exit", 116);
        exitButton.Click += (_, _) => ExitRequested?.Invoke();
        _menuPanel.AddChild(exitButton);

        _statusText = CreateLabel(string.Empty, 16);
        _statusText.Anchor(Anchor.Bottom);
        _statusText.Y = -36;
        _statusText.Visible = false;
        _menuPanel.AddChild(_statusText);

        _newGameButton.IsFocused = true;
    }

    private void BuildSettings()
    {
        _settingsPanel = new Panel();
        _settingsPanel.Dock(Dock.Fill);
        _root.AddChild(_settingsPanel);

        var title = CreateLabel("Setting", 40);
        title.Anchor(Anchor.Center);
        title.Y = -70;
        _settingsPanel.AddChild(title);

        var info = CreateLabel("Audio and display options will go here.", 18);
        info.Anchor(Anchor.Center);
        info.Y = -16;
        _settingsPanel.AddChild(info);

        _settingsBackButton = CreateMenuButton("Back", 40);
        _settingsBackButton.Click += (_, _) => ShowMenu();
        _settingsPanel.AddChild(_settingsBackButton);
    }

    private void ShowMenu()
    {
        _menuPanel.IsVisible = true;
        _settingsPanel.IsVisible = false;
        _newGameButton.IsFocused = true;
    }

    private void ShowSettings()
    {
        SetStatus(string.Empty);
        _menuPanel.IsVisible = false;
        _settingsPanel.IsVisible = true;
        _settingsBackButton.IsFocused = true;
    }

    private static TextRuntime CreateLabel(string text, int fontSize)
    {
        var label = new TextRuntime
        {
            Text = text,
            Font = "Arial",
            FontSize = fontSize,
            Red = 255,
            Green = 255,
            Blue = 255,
            Width = 0,
            WidthUnits = DimensionUnitType.RelativeToChildren,
            Height = 0,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        return label;
    }

    private static Button CreateMenuButton(string text, float y)
    {
        var button = new Button
        {
            Text = text
        };
        button.Anchor(Anchor.Center);
        button.Width = 220;
        button.Height = 32;
        button.Y = y;

        var visual = (ButtonVisual)button.Visual;
        visual.BackgroundColor = Color.Transparent;
        visual.ForegroundColor = Color.White;
        visual.FocusedIndicatorColor = MenuHighlight;
        visual.TextInstance.Font = "Arial";
        visual.TextInstance.FontSize = 20;
        visual.TextInstance.HorizontalAlignment = HorizontalAlignment.Center;
        visual.TextInstance.VerticalAlignment = VerticalAlignment.Center;
        button.UpdateState();

        return button;
    }
}
