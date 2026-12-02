using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class DamageAction : BaseAction
{

    [Export]
    TargetingConfig target;
    
    public override void run(TriggerContext triggerData)
    {
        Array<UnitResource> targets = target.getTargets(triggerData);
        foreach (UnitResource target in targets)
        {
            GD.Print("the target has taken damage i thinlk");
            target.takePhysicalDamage(333333);
        }
    }

}
