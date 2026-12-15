using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class TeamSynergyDisplay : VBoxContainer
{
    [Export]
    AutochessEngine engine;

    GlobalAccess global;

    [Export]
    public PackedScene synergyDisplay;



    public void render()
    {

        foreach (Node child in GetChildren()) child.QueueFree();

        Godot.Collections.Dictionary<string, int> SynergyToCount = [];
        foreach (UnitResource unit in engine.boardState.UnitsOfTeam(0))
        {
            foreach (string synergy in unit.Synergies)
            {
                SynergyToCount[synergy] = SynergyToCount.GetValueOrDefault(synergy,0) + 1;
            }
        }

        foreach (string synergy in SynergyToCount.Keys)
        {
            GD.Print(synergy);
            GD.Print(global.addedSynergies);
            if (!global.addedSynergies.ContainsKey(synergy))
            {
                continue;
            }
            int count = SynergyToCount[synergy];
            GD.Print("theres a count of ", synergy, " at ", count);
            SynergyElementDisplay instance = synergyDisplay.Instantiate<SynergyElementDisplay>();
            AddChild(instance);
            instance.currentTier = count;
            instance.render();
        }
    }

    public override void _Ready()
    {
        global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        engine.boardState.SynergyUpdate += render;
        render();
    }
}
