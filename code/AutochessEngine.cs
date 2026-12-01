using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Array = Godot.Collections.Array;


[GlobalClass]
public partial class AutochessEngine : Node
{
    [Export]
    public BoardStateResource boardState;

    public override async void _Ready()
    {
        int tickNum = 0;
        while (boardState.IsCleared() == -1)
        {  

            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            tickNum += 1;
            GD.Print("TICK #",tickNum, "--------------------------");            
            foreach (UnitResource unit in boardState.unitPositioning.Values)
            {
                unit._walkTickAccumulation += unit.Walkspeed;
                if (unit._walkTickAccumulation >= 1)
                {
                    pathfind(unit);
                    unit._walkTickAccumulation -= 1;
                    GD.Print(unit, " walked!");
                }
            }
            foreach (UnitResource unit in boardState.unitPositioning.Values)
            {
                if (boardState.attackerInRangeOfDefender(unit,unit.target))
                {
                    unit.target.basicAttack(unit.target);
                    GD.Print(unit, " attacked ", unit.target);
                }
            }

            foreach (UnitResource unit in boardState.unitPositioning.Values)
            {
                if (unit.HP <= 0)
                {
                    boardState.removeUnit(unit);
                    GD.Print("unit ", unit, " died");
                }
            }

            GD.Print(boardState.ToString());
        }
    }

    public void pathfind(UnitResource unit)
    {
        if (unit.target == null || !GodotObject.IsInstanceValid(unit.target) || unit.target.HP <= 0) 
        {
            //temperary target definition
            int[] teamRerouting = [1,0];
            int TargetTeam = teamRerouting[unit.Team];
            unit.target = boardState.UnitsOfTeam(TargetTeam).PickRandom();
        }

        Vector2I start = boardState.PositionOfUnit(unit);
        Vector2I end = boardState.PositionOfUnit(unit.target);
        
        Array<Vector2I> path = pathfindPoint(start,end);
        boardState.moveUnitToPoint(unit,path.FirstOrDefault(start));


    }
    public Array<Vector2I> pathfindPoint(Vector2I start, Vector2I end) {

        Array<Vector2I> pointsChecked = [];


        Array<Vector2I> pointsToCheck = [start];   
        Array<Vector2I> directions = [new Vector2I(-1,0), new Vector2I(1,0), new Vector2I(0,1), new Vector2I(0,-1)];
        Godot.Collections.Dictionary<Vector2I,Vector2I> pointToSource = []; // refers to the source of a specific point

        while (pointsToCheck.Count() > 0 && !pointsChecked.Contains(end))
        {
            Vector2I closestPoint = pointsToCheck[0];
            int closestPointVal = 99999;
            foreach (Vector2I point in pointsToCheck)
            {
                int dist = Math.Max(Math.Abs(point.X - end.X) , Math.Abs(point.Y - end.Y));
                if (dist < closestPointVal)
                {
                    closestPointVal = dist;
                    closestPoint = point;
                }
            }

            foreach (Vector2I dir in directions)
            {
                Vector2I newPoint = dir + closestPoint;
                newPoint.X = Math.Clamp(newPoint.X,0,boardState.Size.X - 1);
                newPoint.Y = Math.Clamp(newPoint.Y,0,boardState.Size.Y - 1);
                

                if (pointsChecked.Contains(newPoint) || pointsToCheck.Contains(newPoint)) {
                    continue;
                }

                if (newPoint == closestPoint)
                {
                    continue;
                }

                if (boardState.unitPositioning.GetValueOrDefault(newPoint,null) != null && newPoint != end)
                {
                    continue;
                }

                pointsToCheck.Add(newPoint);
                pointToSource[newPoint] = closestPoint;
                    
            }

            pointsToCheck.Remove(closestPoint);
            pointsChecked.Add(closestPoint);
        }

        Array<Vector2I> path = [];
        Vector2I processingPos = end;

        while (processingPos != start)
        {
            path.Insert(0,processingPos);
            processingPos = pointToSource[processingPos];
        }

        return path;
    }
}
