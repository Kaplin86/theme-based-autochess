using Godot;
using System;
using System.Numerics;
using Godot.Collections;
using System.Linq;

[GlobalClass]
public partial class BoardStateResource : Resource
{
    [Export]
    public Godot.Collections.Dictionary<Godot.Vector2I,UnitResource> unitPositioning = [];

    [Export]
    public Godot.Vector2I Size = new Vector2I(10,10);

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
                    teamMember = unitPositioning[new Vector2I(x,y)].Team.ToString();
                }
                StringBuild += teamMember;
            }
            StringBuild += "\n";
        }
        return StringBuild;
    }
}
