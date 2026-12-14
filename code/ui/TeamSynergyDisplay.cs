using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class TeamSynergyDisplay : VBoxContainer
{
    [Export]
    AutochessEngine engine;

    [Export]
    public PackedScene synergyDisplay;

    public void render()
    {

        foreach (Node child in GetChildren()) child.QueueFree();

        Godot.Collections.Dictionary<string, int> SynergyToCount = [];
        foreach (UnitResource unit in engine.boardState.unitPositioning.Values)
        {
            foreach (string synergy in unit.Synergies)
            {
                SynergyToCount[synergy] = SynergyToCount.GetValueOrDefault(synergy,0) + 1;
            }
        }

        foreach (string synergy in SynergyToCount.Keys)
        {
            int count = SynergyToCount[synergy];
            SynergyElementDisplay instance = synergyDisplay.Instantiate<SynergyElementDisplay>();
            AddChild(instance);
            instance.currentTier = count;
        }
    }
}
