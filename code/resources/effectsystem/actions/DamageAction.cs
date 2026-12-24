using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class DamageAction : BaseAction
{

    [Export]
    TargetingConfig target;

    [Export]
    BaseValueChunk damage;
    
    public override void run(TriggerContext triggerData)
    {

        if (triggerData.getValue("hostUnit").Obj is not UnitResource hostUnit)
        {
            return;
        }

        Array<UnitResource> targets = target.getTargets(triggerData);
        foreach (UnitResource target in targets)
        {
            target.takePhysicalDamage((int)damage.calculate(triggerData), hostUnit);
        }
    }

    public override string getDescription()
    {
        return "Deals physical damage to all inputted units based on damage.\nDoes not ignore defenses.";
    }

}
