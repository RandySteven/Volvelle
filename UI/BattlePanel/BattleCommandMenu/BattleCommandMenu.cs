using Gum.Forms.Controls;

public sealed class BattleCommandMenu
{
    private Button _attackButton;
    private Button _defendButton;
    private Button _itemButton;
    private Button _skillButton;
    private Button _runButton;

    public BattleCommandMenu()
    {
        InitButton();
    }
    public void Show()
    {
        //TODO: implement show battle command menu
        FrameworkElement.UpKeyCombos.Clear();
        FrameworkElement.DownKeyCombos.Clear();
        FrameworkElement.LeftKeyCombos.Clear();
        FrameworkElement.RightKeyCombos.Clear();

        _attackButton.Click += OnAttackButtonClick;
        _defendButton.Click += OnDefendButtonClick;
        _itemButton.Click += OnItemButtonClick;
        _skillButton.Click += OnSkillButtonClick;
        _runButton.Click += OnRunButtonClick;
    }

    private void OnAttackButtonClick(object? sender, System.EventArgs e)
    {
        //TODO: implement on attack button click
    }

    private void OnDefendButtonClick(object? sender, System.EventArgs e)
    {
        //TODO: implement on defend button click
    }

    private void OnItemButtonClick(object? sender, System.EventArgs e)
    {
        //TODO: implement on item button click
    }

    private void OnSkillButtonClick(object? sender, System.EventArgs e)
    {
        //TODO: implement on skill button click
    }

    private void OnRunButtonClick(object? sender, System.EventArgs e)
    {
        //TODO: implement on run button click
    }

    public void Hide()
    {
        //TODO: implement hide battle command menu
    }

    private void InitButton()
    {
        _attackButton = new Button()
        {
            Text = "Attack"
        };
        _defendButton = new Button()
        {
            Text = "Defend"
        };
        _itemButton = new Button()
        {
            Text = "Item"
        };
        _skillButton = new Button()
        {
            Text = "Skill"
        };
        _runButton = new Button()
        {
            Text = "Run"
        };
    }
}