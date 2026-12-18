using Godot;
using System;
using System.Collections.Generic;
using System.Net.Http;

[GlobalClass]
public partial class UnitStatbar : Panel
{
    
    [Export]
    public UnitResource bindedUnit;

    [Export]
    public Godot.Collections.Dictionary<StringName,Godot.Range> StatToBar = new();

    public override async void _Process(double delta)
    {
        if (bindedUnit != default)
        {
            if (bindedUnit.Team == 1)
            {
                TextureProgressBar bar = (TextureProgressBar)StatToBar["HP"];
                bar.TintProgress = Color.FromHsv(0,1,1);
            }


            foreach (StringName stat in StatToBar.Keys)
            {
                
                Godot.Range bar = StatToBar[stat];
                bar.Value = (double)bindedUnit.Get(stat);
                bar.MaxValue = (double)bindedUnit.Get("Max"+stat);
            }
        }
        
    }
}
