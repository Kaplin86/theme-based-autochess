using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class MultiAction : BaseAction
{

    [Export]
    BaseAction action1;

    [Export]
    BaseAction action2;
    
    public override void run(TriggerContext triggerData)
    {
        action1.run(triggerData);
        action2.run(triggerData);
    }

    public override string getDescription()
    {
        return "Fires both actions\n(Action 1 goes first)";
    }

}
