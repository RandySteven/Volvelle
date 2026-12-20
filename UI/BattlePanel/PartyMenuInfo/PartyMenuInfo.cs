using System.Collections.Generic;
using Volvelle.Logic.Services.Battles;

namespace Volvelle.UI.BattlePanel.PartyMenuInfo;

public sealed class PartyMenuInfoUi
{
    private List<Character> _party;

    public PartyMenuInfoUi(List<Character> party)
    {
        _party = party;
    }

    public void SetParty(List<Character> party)
    {
        _party = party ?? new List<Character>();
    }

    public void Show()
    {
        //TODO: implement show party menu info
        if (_party == null)
        {
            return;
        }

        foreach (var character in _party)
        {
            if (character == null)
            {
                continue;
            }

            var partyInfoCard = new PartyInfoCard(character.Name,
                0,
                0,
                0,
                0);
            partyInfoCard.Show();
        }
    }

    public void Hide()
    {
        //TODO: implement hide party menu info
    }
}