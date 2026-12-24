using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class StatChangeAction : BaseAction
{

    [Export]
    TargetingConfig target;

    [Export]
    String stat = "PhysicalDamageStat";

    [Export]
    BaseValueChunk change;

    [Export]
    bool permenant = false;

    public override void run(TriggerContext triggerData)
    {

        Array<UnitResource> targets = target.getTargets(triggerData);
        foreach (UnitResource target in targets)
        {
            target.Set(stat, (float)target.Get(stat) + change.calculate(triggerData));
        }
    }

    public override string getDescription()
    {
        return "Modifies the specified stat for all inputted units by change";
    }

}
