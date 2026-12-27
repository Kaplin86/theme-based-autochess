using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Array = Godot.Collections.Array;


[GlobalClass]
public partial class AutochessEngine : Node
{
	[Export]
	public BoardStateResource boardState;

	[Export]
	public BoardStateResource beforeBattleState;

	GlobalAccess global;

    public override void _Ready()
    {
        global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
    }

	[Signal]
    public delegate void BattleEndEventHandler();

	[Signal]
    public delegate void SynergyUpdateEventHandler();

	public void fireSynergyUpdate()
	{
		EmitSignal(SignalName.SynergyUpdate);
	}


	public void makeRandom()
	{
		boardState.unitPositioning.Clear();

		for (int i = 0; i<7;i++)
		{
			Vector2I pos = new Vector2I(new RandomNumberGenerator().RandiRange(0,9),new RandomNumberGenerator().RandiRange(0,9));
			UnitResource newUnit = new UnitResource();
			newUnit.Team = new RandomNumberGenerator().RandiRange(0,1);
			boardState.unitPositioning[pos] = newUnit;
		}

	}

	public void setupUnitDefaultAbility(UnitResource unit)
	{
		unit.ability = null;
		string key = unit.DefaultAbilityName;
		var thinkingAbility = global.addedUnitAbilities.GetValueOrDefault(key,null);
		if (thinkingAbility is UnitAbilityResource unitability)
		{
			unit.ability = unitability;
		}
	}

	public bool resetAnimNotifier = false;

	public void start()
	{
		beforeBattleState = (BoardStateResource)boardState.DuplicateDeep(Resource.DeepDuplicateMode.All);
		boardState.synergyUpdateFire();
		applySynergys(0);
		applySynergys(1);
		Godot.Timer timer = (Godot.Timer)GetChild(0);
		timer.Start();

		foreach (UnitResource unit in boardState.unitPositioning.Values)
		{
			TriggerContext context = new TriggerContext();
			context.addData("hostUnit",unit);
			unit.fireTriggers<OnCombatStart>(context);
		} 
	}

	public void finished()
	{
		boardState = beforeBattleState;
		boardState.pruneTeam(1);
		Godot.Timer timer = (Godot.Timer)GetChild(0);
		timer.Stop();
		EmitSignal(SignalName.BattleEnd);
	}

	public void applySynergys(int team)
	{
		Godot.Collections.Dictionary<string, int> SynergyToCount = [];
        foreach (UnitResource unit in boardState.UnitsOfTeam(team))
        {
            foreach (string synergy in unit.Synergies)
            {
                SynergyToCount[synergy] = SynergyToCount.GetValueOrDefault(synergy,0) + 1;
            }
        }
		foreach (string synergy in SynergyToCount.Keys)
		{
			if (global.addedSynergies.ContainsKey(synergy))
			{
				SynergyResource synergyRes = global.addedSynergies[synergy];

				int highestTier = synergyRes.floorValueToHighestTier(SynergyToCount[synergy]);
				
				if (synergyRes.synergyProperties.ContainsKey(highestTier))
				{
					Array<BaseTrigger> effects = (Array<BaseTrigger>)synergyRes.synergyProperties[highestTier]["effects"];

					foreach (UnitResource unit in boardState.UnitsOfTeam(team))
					{
						foreach (BaseTrigger trigger in effects)
						{
							unit.addedTriggers.Add(trigger);
						}
						
					}
				}
				

			}
		}
	}

	public void tick()
	{
		if (boardState.IsCleared() != -1)
		{
			finished();
			return;
		}

		resetAnimNotifier = true;
		foreach (UnitResource unit in boardState.unitPositioning.Values)
		{
			unit.lastAction = UnitResource.actionContext.idle;
			unit._walkTickAccumulation += unit.Walkspeed;
			unit.boardState = boardState;
			if (unit._walkTickAccumulation >= 1)
			{
				pathfind(unit);
				unit._walkTickAccumulation -= 1;
				unit.lastAction = UnitResource.actionContext.walk;
				GD.Print(unit.ResourceName, " walked!");
			}
		}
		foreach (UnitResource unit in boardState.unitPositioning.Values)
		{
			if (!IsInstanceValid(unit))
			{
				continue;
			}
			unit.Mana = Math.Min(unit.MaxMana,unit.Mana + 5);
			if (boardState.attackerInRangeOfDefender(unit,unit.target))
			{
				if (unit.Mana == unit.MaxMana && IsInstanceValid(unit.ability))
				{
					unit.lastAction = UnitResource.actionContext.cast;
					unit.useAbility(unit.target);
					
				} else
				{
					unit.basicAttack(unit.target);
					unit.lastAction = UnitResource.actionContext.attack;
				}
				
			}
		}

		foreach (UnitResource unit in boardState.unitPositioning.Values)
		{
			if (unit.HP <= 0)
			{
				boardState.removeUnit(unit);
			}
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

        if (!boardState.attackerInRangeOfDefender(unit,unit.target)) {
            Vector2I start = boardState.PositionOfUnit(unit);
            Vector2I end = boardState.PositionOfUnit(unit.target);
            
            Array<Vector2I> path = pathfindPoint(start,end);
            boardState.moveUnitToPoint(unit,path.FirstOrDefault(start));
        }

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

		if (!pointsChecked.Contains(end))
		{
			return path;
		}
		Vector2I processingPos = end;

		while (processingPos != start)
		{
			path.Insert(0,processingPos);
			processingPos = pointToSource[processingPos];
		}

		return path;
	}

	public void rebindBoardStateSynergyConnection()
	{
		if (!boardState.IsConnected("SynergyUpdate",Callable.From(EmitSignalSynergyUpdate)))
		{
			boardState.SynergyUpdate += EmitSignalSynergyUpdate;
		}
	}

    public async void  AddUnit(UnitResource unit, Vector2I pos, int team)
    {
        UnitResource copy = (UnitResource)unit.Duplicate(true);
		copy.Team = team;
		setupUnitDefaultAbility(copy);
		boardState.unitPositioning[pos] = copy;
		rebindBoardStateSynergyConnection();
		await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		boardState.synergyUpdateFire();
    }

}
