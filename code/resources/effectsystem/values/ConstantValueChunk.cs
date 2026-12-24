using Godot;
using System;

[GlobalClass]
public partial class ConstantValueChunk : BaseValueChunk
{
    
    [Export(PropertyHint.Range, "-999999999999,999999999999,0.01")]
    float value = 0;

    public override float calculate(TriggerContext triggerData)
    {
        return value;
    }

    public override string getDescription()
    {
        return "Returns a constant value.";
    }

}
