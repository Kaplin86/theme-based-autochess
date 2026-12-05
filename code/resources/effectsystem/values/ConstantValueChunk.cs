using Godot;
using System;

[GlobalClass]
public partial class ConstantValueChunk : BaseValueChunk
{
    
    [Export]
    float value = 0;

    public override float calculate(TriggerContext triggerData)
    {
        return value;
    }

}
