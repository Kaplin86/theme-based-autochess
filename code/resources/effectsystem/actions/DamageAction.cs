using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class DamageAction : BaseAction
{

    [Export]
    TargetingConfig target;

    [Export]
    BaseAction action2;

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
            GD.Print("KYA BOOOMM!!! ", (int)damage.calculate(triggerData), " DAMAGE!!");
            target.takePhysicalDamage((int)damage.calculate(triggerData), hostUnit);
            
        }
    }

}
