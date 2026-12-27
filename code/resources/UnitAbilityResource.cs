using Godot;
using System;
using Godot.Collections;
using Array = Godot.Collections.Array;

[GlobalClass]
public partial class UnitAbilityResource : Resource
{

    [Export]
    public string UniqueName = "";

    [Export]
    public string AbilityName = "";

    [Export(PropertyHint.MultilineText)]
    public string AbilityDescription = "";

    [Export]
    public BaseAction AbilityAction;

    [Export]
    public Dictionary<string,string> calculationHints = [];
}