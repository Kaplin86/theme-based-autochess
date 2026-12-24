using Godot;
using System;
using Godot.Collections;
using Array = Godot.Collections.Array;

[GlobalClass]
public partial class UnitResource : Resource
{
    [Export]
    public string Name = "";

    [Export]
    public Array<string> Synergies = [];

    [Export]
    public string AbilityName = "";

    [Export(PropertyHint.MultilineText)]
    public string AbilityDescription = ""; 

    [Export]
    public string themepack = "";

    [Export]
    public string baseName = "";

     [Export]
    public int Team = 1;


    [Export]
    public int HP = 100;

    [Export]
    public int MaxHP = 100;

    [Export]
    public int Mana = 0;

    [Export]
    public int MaxMana = 0;

    // The amount of "walk per engine tick". For example, if this is 1, the unit will move every tick. If its 0.5, then they move every other tick.
    [Export]
    public float Walkspeed = 0.35F;

    public float _walkTickAccumulation = 0.0f;

    [Export]
    public BoardStateResource boardState;

    // The base damage the unit deals
    [Export]
    public int PhysicalDamageStat = 25;

    // The defensive shield of the unit
    [Export]
    public int PhysicalDefenseStat = 3;

    // The base damage the unit deals for spells
    [Export]
    public int MagicPower = 25;

    // The defensive shield of the unit
    [Export]
    public int MagicDefenseStat = 3;

    // The range the unit attacks from
    [Export]
    public int Range = 3;

    [Export]
    public BaseAction ability;

    [Export]
    public Array<BaseTrigger> addedTriggers = [];

    [ExportGroup("Config")]
    [Export]
    public int FPS = 3;

    [Export]
    public int idle_animLength = 1;
    [Export]
    public int Lattack_animLength = 1;

    [Export]
    public int LUattack_animLength = 1;

    [Export]
    public int Uattack_animLength = 1;

    [Export]
    public int RUattack_animLength = 1;

    [Export]
    public int Rattack_animLength = 1;

    [Export]
    public int RDattack_animLength = 1;

    [Export]
    public int Dattack_animLength = 1;

    [Export]
    public int LDattack_animLength = 1;


    public UnitResource target;

    public enum actionContext {idle, walk, attack, cast}
    public actionContext lastAction = actionContext.idle;


    public void takePhysicalDamage(int amount, UnitResource source)
    {
        HP -= Convert.ToInt32(Math.Round(amount / (1 + (0.05 * PhysicalDefenseStat))));
        
        TriggerContext context = new TriggerContext();
        context.addData("hostUnit",this);
        context.addData("attackingUnit",source);
        fireTriggers<OnHitTrigger>(context);
    
    }

    public void basicAttack(UnitResource target)
    {
        target.takePhysicalDamage(PhysicalDamageStat,this);
    }

     public void useAbility(UnitResource target)
    {
        Mana = 0;
        if (IsInstanceValid(ability))
        {
            TriggerContext context = new TriggerContext();
            context.data["hostUnit"] = this;
            ability.run(context);
        }
        
    }

    public void fireTriggers<T>(TriggerContext context) where T : BaseTrigger
    {
        foreach (BaseTrigger trigger in addedTriggers)
        {
            if (trigger is T)
            {
                GD.Print(this.ResourceName," fired their ", trigger.GetType().Name);
                trigger.Fire(context);
            }
        }
    }
}
