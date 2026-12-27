using Godot;
using System;

[GlobalClass]
public partial class ReporterValueChunk : BaseValueChunk
{
    
    [Export]
    BaseValueChunk reported;

    [Export]
    public string key = "!1";

    public override float calculate(TriggerContext triggerData)
    {
        return reported.calculate(triggerData);
    }

    public override string getDescription()
    {
        return "Provides a value for the ability description.\nWhen the description ability is generated, it replaces any instance of the key with the calculated value of the connected value change\nDoes not support values aquired from units other than the host unit.";
    }

}
