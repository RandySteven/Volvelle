using System.Collections.Generic;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;

namespace Volvelle.UI.MainMenu;

public sealed class InputNameUi
{
    private const int MaxNameLength = 8;
    private const int Columns = 10;
    private const float CellWidth = 36f;
    private const float CellHeight = 34f;
    private const float CellGap = 10f;
    private const float CellPitch = CellWidth + CellGap;

    private static readonly string[] LetterRows =
    {
        "ABCDEFGHIJ",
        "KLMNOPQRST",
        "UVWXYZ",
        "abcdefghij",
        "klmnopqrst",
        "uvwxyz"
    };

    private readonly List<NameCell[]> _rows = new();

    private Panel _root;
    private TextRuntime _nameText;
    private int _row;
    private int _column;
    private string _name = string.Empty;
    private float _blinkTime;
    private bool _cursorVisible = true;

    public event System.Action<string> NameConfirmed;
    public event System.Action Cancelled;

    public static Color ClearColor => MainMenuUi.ClearColor;

    public void Show()
    {
        // The main menu registers arrow keys for Gum focus movement. This screen
        // moves its own cursor, so those bindings must not also run here.
        FrameworkElement.UpKeyCombos.Clear();
        FrameworkElement.DownKeyCombos.Clear();
        FrameworkElement.LeftKeyCombos.Clear();
        FrameworkElement.RightKeyCombos.Clear();

        _rows.Clear();
        _name = string.Empty;
        _row = 0;
        _column = 0;
        _blinkTime = 0f;
        _cursorVisible = true;

        _root = new Panel();
        _root.Dock(Dock.Fill);
        _root.AddToRoot();

        var circle = new CircleRuntime();
        circle.Anchor(Anchor.Center);
        circle.Width = 640;
        circle.Height = 640;
        circle.Y = 16;
        UiTheme.StyleManuscript(circle);
        _root.AddChild(circle);

        var title = CreateLabel("Your Name", 34, UiTheme.Rubric);
        title.Anchor(Anchor.Center);
        title.Y = -188;
        _root.AddChild(title);

        _nameText = CreateLabel(string.Empty, 26, UiTheme.Ink);
        _nameText.Anchor(Anchor.Center);
        _nameText.Y = -136;
        _root.AddChild(_nameText);

        var hint = CreateLabel("Arrows move    Enter select    Esc cancel", 16, UiTheme.FadedInk);
        hint.Anchor(Anchor.Center);
        hint.Y = 256;
        _root.AddChild(hint);

        float letterY = -80f;
        foreach (string letters in LetterRows)
        {
            AddLetterRow(letters, letterY);
            letterY += CellPitch;
        }

        AddCommandRow(letterY + 16f);
        RefreshName();
        FocusCurrent();
    }

    public void Update(GameTime gameTime)
    {
        if (_nameText == null || _name.Length >= MaxNameLength)
        {
            return;
        }

        _blinkTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_blinkTime < 0.45f)
        {
            return;
        }

        _blinkTime = 0f;
        _cursorVisible = !_cursorVisible;
        RefreshName();
    }

    public void Move(int dx, int dy)
    {
        if (_rows.Count == 0)
        {
            return;
        }

        if (dx != 0)
        {
            int length = _rows[_row].Length;
            _column = (_column + dx % length + length) % length;
        }

        if (dy != 0)
        {
            _row = (_row + dy % _rows.Count + _rows.Count) % _rows.Count;
            _column = System.Math.Min(_column, _rows[_row].Length - 1);
        }

        FocusCurrent();
    }

    public void Delete()
    {
        if (_name.Length == 0)
        {
            return;
        }

        _name = _name[..^1];
        ShowCursor();
    }

    public void Cancel()
    {
        Cancelled?.Invoke();
    }

    private void AddLetterRow(string letters, float y)
    {
        var row = new NameCell[letters.Length];
        for (int column = 0; column < letters.Length; column++)
        {
            char character = letters[column];
            row[column] = CreateCell(
                character.ToString(),
                CellAction.Character,
                character,
                ColumnX(column),
                y,
                CellWidth);
        }

        BindRow(row);
    }

    private void AddCommandRow(float y)
    {
        (string Label, CellAction Action)[] commands =
        {
            ("Space", CellAction.Space),
            ("Del", CellAction.Delete),
            ("End", CellAction.Confirm)
        };

        const float width = 112f;
        const float gap = 18f;
        float total = commands.Length * width + (commands.Length - 1) * gap;
        float left = -total / 2f;
        var row = new NameCell[commands.Length];
        for (int column = 0; column < commands.Length; column++)
        {
            float x = left + column * (width + gap) + width / 2f;
            row[column] = CreateCell(commands[column].Label, commands[column].Action, '\0', x, y, width);
        }

        BindRow(row);
    }

    private void BindRow(NameCell[] row)
    {
        _rows.Add(row);
        int rowIndex = _rows.Count - 1;
        for (int column = 0; column < row.Length; column++)
        {
            int columnIndex = column;
            row[column].Button.Click += (_, _) =>
            {
                _row = rowIndex;
                _column = columnIndex;
                Activate(row[columnIndex]);
            };
        }
    }

    private NameCell CreateCell(string text, CellAction action, char character, float x, float y, float width)
    {
        var button = new Button
        {
            Text = text
        };
        button.Anchor(Anchor.Center);
        // The default button height grows with its text, which made these tiles
        // taller than the row pitch and stack on top of each other.
        button.WidthUnits = DimensionUnitType.Absolute;
        button.HeightUnits = DimensionUnitType.Absolute;
        button.Visual.WidthUnits = DimensionUnitType.Absolute;
        button.Visual.HeightUnits = DimensionUnitType.Absolute;
        button.Width = width;
        button.Height = CellHeight;
        button.X = x;
        button.Y = y;

        UiTheme.StyleButton(
            button,
            UiTheme.ParchmentShade,
            UiTheme.Ink,
            width > CellWidth ? 16 : 18);
        _root.AddChild(button);

        return new NameCell
        {
            Action = action,
            Character = character,
            Button = button
        };
    }

    private void Activate(NameCell cell)
    {
        switch (cell.Action)
        {
            case CellAction.Character:
                Append(cell.Character);
                break;
            case CellAction.Space:
                Append(' ');
                break;
            case CellAction.Delete:
                Delete();
                break;
            case CellAction.Confirm:
                Confirm();
                break;
        }

        FocusCurrent();
    }

    private void Append(char character)
    {
        if (_name.Length >= MaxNameLength)
        {
            return;
        }

        if (character == ' ' && (_name.Length == 0 || _name[^1] == ' '))
        {
            return;
        }

        _name += character;
        ShowCursor();
    }

    private void Confirm()
    {
        string name = _name.Trim();
        if (name.Length == 0)
        {
            return;
        }

        NameConfirmed?.Invoke(name);
    }

    private void ShowCursor()
    {
        _cursorVisible = true;
        _blinkTime = 0f;
        RefreshName();
    }

    private void RefreshName()
    {
        var slots = new string[MaxNameLength];
        for (int i = 0; i < MaxNameLength; i++)
        {
            if (i < _name.Length)
            {
                slots[i] = _name[i] == ' ' ? "_" : _name[i].ToString();
            }
            else if (i == _name.Length)
            {
                slots[i] = _cursorVisible ? "_" : ".";
            }
            else
            {
                slots[i] = ".";
            }
        }

        _nameText.Text = string.Join("  ", slots);
    }

    private void FocusCurrent()
    {
        for (int row = 0; row < _rows.Count; row++)
        {
            NameCell[] cells = _rows[row];
            for (int column = 0; column < cells.Length; column++)
            {
                cells[column].Button.IsFocused = row == _row && column == _column;
            }
        }
    }

    private static float ColumnX(int column)
    {
        float gridWidth = Columns * CellPitch - CellGap;
        float left = -gridWidth / 2f;
        return left + column * CellPitch + CellWidth / 2f;
    }

    private static TextRuntime CreateLabel(string text, int fontSize, Color color)
    {
        return UiTheme.Label(text, fontSize, color);
    }

    private enum CellAction
    {
        Character,
        Space,
        Delete,
        Confirm
    }

    private sealed class NameCell
    {
        public CellAction Action;
        public char Character;
        public Button Button;
    }
}
