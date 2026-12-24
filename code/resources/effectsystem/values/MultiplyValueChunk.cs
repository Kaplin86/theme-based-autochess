using Godot;
using System;

[GlobalClass]
public partial class MultiplyValueChunk : BaseValueChunk
{
    
    [Export]
    BaseValueChunk value1;

    [Export]
    BaseValueChunk value2;

    public override float calculate(TriggerContext triggerData)
    {
        return value2.calculate(triggerData) * value2.calculate(triggerData);
    }

    public override string getDescription()
    {
        return "Multiplies two value chunks.";
    }

}
