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
    int damage = 5;
    
    public override void run(TriggerContext triggerData)
    {

        if (triggerData.getValue("hostUnit").Obj is not UnitResource hostUnit)
        {
            return;
        }

        Array<UnitResource> targets = target.getTargets(triggerData);
        foreach (UnitResource target in targets)
        {
            GD.Print("KYA BOOOMM!!! ", damage, " DAMAGE!!");
            target.takePhysicalDamage(damage, hostUnit);
            
        }
    }

}
