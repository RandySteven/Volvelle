using System;
using System.Collections.Generic;
using Volvelle.Entiites.Models;
using Volvelle.Repositories;
using Volvelle.UI.BattlePanel.EnemyInfo;
using Volvelle.UI.BattlePanel.PartyMenuInfo;

namespace Volvelle.UI.BattlePanel;

public sealed class BattleUi
{
    private readonly PartyRepository _partyRepository;
    private readonly EnemyRepository _enemyRepository;
    private readonly BattleCommandMenu _battleCommandMenu;
    private readonly PartyMenuInfoUi _partyInfoMenu;
    private readonly EnemyInfoUi _enemyInfoMenu;
    private bool _shown;

    public BattleUi(
        PartyRepository partyRepository,
        EnemyRepository enemyRepository,
        BattleCommandMenu battleCommandMenu,
        PartyMenuInfoUi partyInfoMenu,
        EnemyInfoUi enemyInfoMenu)
    {
        _partyRepository = partyRepository ?? throw new ArgumentNullException(nameof(partyRepository));
        _enemyRepository = enemyRepository ?? throw new ArgumentNullException(nameof(enemyRepository));
        _battleCommandMenu = battleCommandMenu ?? throw new ArgumentNullException(nameof(battleCommandMenu));
        _partyInfoMenu = partyInfoMenu ?? throw new ArgumentNullException(nameof(partyInfoMenu));
        _enemyInfoMenu = enemyInfoMenu ?? throw new ArgumentNullException(nameof(enemyInfoMenu));
    }

    public void Show()
    {
        if (_shown)
        {
            return;
        }

        _battleCommandMenu.Show();
        ReadPartyToPartyInfo();
        ReadEnemyToEnemyInfo();
        _shown = true;
    }

    private void ReadPartyToPartyInfo()
    {
        var characters = new List<Character>();
        List<Party> selectedParties = _partyRepository.GetSelectedParties();
        if (selectedParties != null)
        {
            foreach (var party in selectedParties)
            {
                if (party?.Character != null)
                {
                    characters.Add(party.Character);
                }
            }
        }

        _partyInfoMenu.SetParty(characters);
        _partyInfoMenu.Show();
    }

    private void ReadEnemyToEnemyInfo()
    {
        List<Enemy> enemies = _enemyRepository.GetAll() ?? new List<Enemy>();
        _enemyInfoMenu.SetEnemies(enemies);
        _enemyInfoMenu.Show();
    }

    public void Hide()
    {
        if (!_shown)
        {
            return;
        }

        _battleCommandMenu.Hide();
        _partyInfoMenu.Hide();
        _enemyInfoMenu.Hide();
        _shown = false;
    }
}
