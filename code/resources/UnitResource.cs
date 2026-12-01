using Godot;
using System;
using Godot.Collections;
using Array = Godot.Collections.Array;

[GlobalClass]
public partial class UnitResource : Resource
{
    [Export]
    public String Name = "";

     [Export]
    public int Team = 1;


    [Export]
    public int HP = 100;

    [Export]
    public int MaxHP = 100;

    // The amount of "walk per engine tick". For example, if this is 1, the unit will move every tick. If its 0.5, then they move every other tick.
    [Export]
    public float Walkspeed = 0.35F;

    // The base damage the unit deals
    [Export]
    public int PhysicalDamageStat = 25;

    // The defensive shield of the unit
    [Export]
    public int PhysicalDefenseStat = 3;

    // The base damage the unit deals for spells
    [Export]
    public int MagicDamageStat = 25;

    // The defensive shield of the unit
    [Export]
    public int MagicDefenseStat = 3;

    // The range the unit attacks from
    [Export]
    public int Range = 3;

    public UnitResource target;
}
