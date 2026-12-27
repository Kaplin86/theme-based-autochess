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
                GD.Print("magic power is giving", 1 + ((float)value / 100.0f));
                return 1 + ((float)value / 100.0f);
            } else
            {
                GD.Print("im getting the basevalue of ", statName);
                return (float)value;
            }
        }
        return 0;
    }

    public override string getDescription()
    {
        return "Returns the value of a specific stat on the unit.\n[treatAsMultiplier] causes the value to become a percentage increase (so 10.0 results in 1.1 with it enabled)";
    }

}
