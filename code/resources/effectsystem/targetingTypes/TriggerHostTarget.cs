using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class TriggerHostTarget : TargetingConfig
{
    public override Array<UnitResource> getTargets(TriggerContext triggerData)
    {
        if (triggerData.data.ContainsKey("hostUnit"))
        {
            Variant val = triggerData.data["hostUnit"];
            return [(UnitResource)val];
        }
        return [];
    }

    public override string getDescription()
    {
        return "Returns the host unit of this chain.\nReturns nothing if no host unit is relevant.";
    }
}
