using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class MainTargetTarget : TargetingConfig
{
    public override Array<UnitResource> getTargets(TriggerContext triggerData)
    {
        if (triggerData.data.ContainsKey("hostUnit"))
        {
            Variant val = triggerData.data["hostUnit"];
            if (val.VariantType == Variant.Type.Object && val.AsGodotObject() is UnitResource)
            {
                UnitResource host = (UnitResource)val;
                return [host.target];
            }
        }
        return [];
    }

    public override string getDescription()
    {
        return "Returns the main target of the host unit of this chain.\nReturns nothing if no host unit is relevant.";
    }
}
