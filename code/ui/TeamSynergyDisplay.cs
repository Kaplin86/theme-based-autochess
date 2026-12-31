using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection;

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

        GD.Print("renderin synergys");

        foreach (Node child in GetChildren()) child.QueueFree();

        Godot.Collections.Dictionary<string, int> SynergyToCount = [];
        foreach (UnitResource unit in engine.boardState.UnitsOfTeam(0))
        {
            foreach (string synergy in unit.Synergies)
            {
                SynergyToCount[synergy] = SynergyToCount.GetValueOrDefault(synergy,0) + 1;
            }
        }

        SynergyToCount.ToImmutableSortedDictionary();

        foreach (string synergy in SynergyToCount.Keys)
        {
           
            if (!global.addedSynergies.ContainsKey(synergy))
            {
                continue;
            }
            int count = SynergyToCount[synergy];
            SynergyElementDisplay instance = synergyDisplay.Instantiate<SynergyElementDisplay>();
            AddChild(instance);
            instance.currentTier = count;
            instance.synergy = global.addedSynergies[synergy];
            instance.render();
        }
    }

    public override void _Ready()
    {
        global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        engine.SynergyUpdate += render;
        render();
        
    }

}
