using Godot;
using System;
using System.Numerics;
using Godot.Collections;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Collections.Generic;

[GlobalClass]
public partial class BoardStateResource : Resource
{

    [Signal]
    public delegate void SynergyUpdateEventHandler();

    [Export]
    public Godot.Collections.Dictionary<Godot.Vector2I,UnitResource> unitPositioning = [];

    [Export]
    public Godot.Vector2I Size = new Vector2I(10,10);

    public void synergyUpdateFire()
    {
        EmitSignal(SignalName.SynergyUpdate);
    }


    public int IsCleared() // Returns -1 if not cleared, otherwise, returns the team number
    {
        Array<int> foundTeams = [];

        foreach (UnitResource unit in unitPositioning.Values)
        {
            if (!foundTeams.Contains(unit.Team))
            {
                int team = unit.Team;
                foundTeams.Add(team);
                if (foundTeams.Count > 1)
                {
                    return -1;
                }
            }
        }
        if (foundTeams.Count == 0)
        {
            return 0;
        }
        return foundTeams[0];
    }

    public override string ToString()
    {
        string StringBuild = "";
        for (int y = 0; y < Size.Y; y++)
        {
            for (int x = 0; x < Size.X; x++)
            {
                string teamMember = "X";
                if (unitPositioning.ContainsKey(new Vector2I(x,y)))
                {
                    teamMember = "[color=blue]";
                    if (unitPositioning[new Vector2I(x,y)].Team == 0 )
                    {
                        teamMember = "[color=red]";
                    }
                    teamMember += unitPositioning[new Vector2I(x,y)].Team.ToString();
                    teamMember += "[/color]";
                }
                StringBuild += teamMember;
            }
            StringBuild += "\n";
        }
        return StringBuild;
    }

    public Array<UnitResource> UnitsOfTeam(int team)
    {
        Array<UnitResource> arr = [];
        foreach (UnitResource unit in unitPositioning.Values)
        {
            if (unit.Team == team)
            {
                arr.Add(unit);
            }
        }
        return arr;
    }

    public Vector2I PositionOfUnit(UnitResource unit)
    {
        foreach (Vector2I pos in unitPositioning.Keys)
        {
            if (unitPositioning[pos] == unit)
            {
                return pos;
            }
        }
        
        return new Vector2I(999,999);
    }

    public bool moveUnitToPoint(UnitResource unit, Vector2I target)
    {
        if (unitPositioning.GetValueOrDefault(target,null) != null)
        {
            return false;
        }
        foreach (Vector2I pos in unitPositioning.Keys)
        {
            if (unitPositioning[pos] == unit)
            {
                unitPositioning.Remove(pos);
                unitPositioning[target] = unit;
                return true;
            }
        }
        return false;
    }

    public bool moveUnitToPointFromBench(UnitResource unit,Vector2I target) //does NOT remove the unit from bench!
    {
        if (unitPositioning.GetValueOrDefault(target,null) != null)
        {
            return false;
        }
        unitPositioning[target] = unit;
        return true;
    }

    public bool attackerInRangeOfDefender(UnitResource attacker, UnitResource defender)
    {
        Vector2I attackerPos = PositionOfUnit(attacker);
        Vector2I defenderPos = PositionOfUnit(defender);

        int dist = Math.Max(Math.Abs(attackerPos.X - defenderPos.X), Math.Abs(attackerPos.Y - defenderPos.Y));
        if (dist <= attacker.Range) {
            return true;
        }
        return false;

    }

    public void removeUnit(UnitResource unit)
    {
        foreach (Vector2I pos in unitPositioning.Keys)
        {
            if (unitPositioning[pos] == unit)
            {
                unitPositioning.Remove(pos);
            }
        }
    }

    public void pruneTeam(int team)
    {
        foreach (Vector2I pos in unitPositioning.Keys)
        {
            if (unitPositioning[pos] is UnitResource unit)
            {
                if (unit.Team == team)
                {
                    unitPositioning.Remove(pos);
                }
            }
        }
    }

}
