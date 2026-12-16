using Gum.Forms.Controls;
using Gum.GueDeriving;

namespace Volvelle.UI.BattlePanel.PartyMenuInfo;

public class PartyInfoCard
{
    private TextRuntime _nameText;
    private TextRuntime _currentHpText;
    private TextRuntime _maxHpText;
    private TextRuntime _currentMpText;
    private TextRuntime _maxMpText;
    private Panel _root;

    public PartyInfoCard(
        string name,
        int currentHp,
        int maxHp,
        int currentMp,
        int maxMp)
    {
        _nameText = new TextRuntime()
        {
            Text = name
        };
        _currentHpText = new TextRuntime()
        {
            Text = currentHp.ToString()
        };
        _maxHpText = new TextRuntime()
        {
            Text = maxHp.ToString()
        };
        _currentMpText = new TextRuntime()
        {
            Text = currentMp.ToString()
        };
        _maxMpText = new TextRuntime()
        {
            Text = maxMp.ToString()
        };
    }

    public void Show()
    {
        //TODO: implement show party info card
    }

    public void Hide()
    {
        //TODO: implement hide party info card
    }
}
