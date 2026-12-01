using Godot;
using Godot.Collections;
using System;
using System.Threading.Tasks;
using Array = Godot.Collections.Array;


[GlobalClass]
public partial class AutochessEngine : Node
{
    [Export]
    public BoardStateResource boardState;

    public override async void _Ready()
    {
        while (boardState.IsCleared() == -1)
        {  

            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            GD.Print(boardState.ToString());
        }
    }

    public void pathfind(UnitResource unit)
    {
        if (unit.target == null || !GodotObject.IsInstanceValid(unit.target) || unit.target.HP <= 0) 
        {
            //temperary target definition
            int[] teamRerouting = [0,1];
            int TargetTeam = teamRerouting[unit.Team];
            unit.target = boardState.UnitsOfTeam(TargetTeam).PickRandom();
        }

        Vector2I start = boardState.PositionOfUnit(unit);
        Vector2I end = boardState.PositionOfUnit(unit.target);

        //im reading how astar works i will fill this in l8r
    }
}
