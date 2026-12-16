using Volvelle.UI.BattlePanel.PartyMenuInfo;

namespace Volvelle.UI.BattlePanel;

public sealed class BattleUi
{
    //List repo parties

    //List repo enemies

    private BattleCommandMenu _battleCommandMenu;
    private PartyMenuInfoUi _partyInfoMenu;
    private EnemyInfo _enemyInfoMenu;

    public void Show()
    {
        _battleCommandMenu.Show();
        _partyInfoMenu.Show();
        _enemyInfoMenu.Show();
    }

    private void ReadPartyToPartyInfo()
    {
    }

    private void ReadEnemyToEnemyInfo()
    {
    }

    public void Hide()
    {
        _battleCommandMenu.Hide();
        _partyInfoMenu.Hide();
        _enemyInfoMenu.Hide();
    }
}
