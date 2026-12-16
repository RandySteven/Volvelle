using System;
using System.Collections.Generic;
using Volvelle.Logic.Services.Battles;

public class BattleManager
{
    private readonly List<Dictionary<ActionCommand, Actor>> _allyCommandList;
    private readonly List<Dictionary<ActionCommand, Actor>> _enemyCommandList;

    public BattleManager(List<Dictionary<ActionCommand, Actor>> allyCommandList, List<Dictionary<ActionCommand, Actor>> enemyCommandList)
    {
        _allyCommandList = allyCommandList;
        _enemyCommandList = enemyCommandList;
    }

    // Triggered when battle event start
    // initiated battle scene
    // retrive current party list info data
    // retrive enemy list info data
    public void StartBattle()
    {
        throw new System.NotImplementedException();
    }

    // Triggered when battle ended 
    // update the money and experience also HP 
    // randomize award items and save to memory
    public void UpdateBattle()
    {
        throw new System.NotImplementedException();
    }

    // Triggered when battle is ongoing
    // Select ally turn based on party list
    // Command ally action
    // Loop for each ally turn
    // Randomize enemy action
    // Loop for each enemy turn
    // async process of decide ally turn and randomize enemy turn
    // Exec
    // Update HP and status of each ally and enemy
    public void BattleLoop()
    {
        //TODO: implement battle loop
        //1. Current ally index
        //2. Choose action based on player choose
        //3a. Decide the target based on player choose if player choose to attack
        //3b. If player choose to defend, then skip to next ally
        //3c. If player choose to use item, if item is can consumeable to consume by ally then target option is ally itself
        //3d. If player choose to use item, if item is not can consumeable to consume by ally then target option is enemy itself
        //4. Execute action
        //5. Update HP and status of each ally and enemy
        //6. Check if all ally or enemy is dead
        //7. If all ally or enemy is dead, then end battle
        //8. If not, then continue to next ally
        //9. If all ally is dead, then end battle
        //10. If all enemy is dead, then end battle
    }

    // Triggered when battle ended responsibility to exit battle scene
    public void EndBattle()
    {
        throw new System.NotImplementedException();
    }
}