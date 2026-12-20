namespace Volvelle.UI.BattlePanel.EnemyInfo;

using Volvelle.Entiites.Models;
using System.Collections.Generic;

public sealed class EnemyInfoUi
{
    private List<Enemy> _enemies = new();

    public void SetEnemies(List<Enemy> enemies)
    {
        _enemies = enemies ?? new List<Enemy>();
    }

    public void Show()
    {
        //TODO: implement show enemy info
    }

    public void Hide()
    {
        //TODO: implement hide enemy info
    }
}
