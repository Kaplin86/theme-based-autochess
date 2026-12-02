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
}
