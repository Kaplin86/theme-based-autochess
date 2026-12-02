using Godot;
using System;

[GlobalClass]
public partial class AddedStat : Resource
{
    /// These are for any stats on the unit that were not originally present on the vanilla unit resource
    
    [Export]
    string internalName = "";

    [Export]
    string displayName = "";

    [Export]
    int min = 0;

    [Export]
    int max = 100;

    [Export]
    int gainedPerTick = 0;
}
