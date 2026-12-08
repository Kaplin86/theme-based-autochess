using Godot;
using System;
using System.ComponentModel;

[GlobalClass]
public partial class GetHolderStat : BaseValueChunk
{

    [Export]
    string statName = "";

    [Export]
    bool treatAsMultiplier = false;

    public override float calculate(TriggerContext triggerData)
    {
        UnitResource host = (UnitResource)triggerData.data["hostUnit"];
        var value = host.Get(statName);
        if (value.VariantType == Variant.Type.Float || value.VariantType == Variant.Type.Int)
        {
            if (treatAsMultiplier)
            {
                return 1 + ((float)value / 100.0f);
            } else
            {
                return (float)value;
            }
        }
        return 0;
    }

}
