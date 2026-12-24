using Godot;
using System;

[GlobalClass]
public partial class OnHitTrigger : BaseTrigger
{
    /// A trigger that runs when the unit possesing it gets hit.
    /// This fires AFTER the unit is hit, but BEFORE the unit dies.
    public override void Fire(TriggerContext input)
    {
        action.run(input);
    }

    public override string getDescription()
    {
        return "Fires when the holder of the chain is hit\n(runs AFTER the unit is hit, but BEFORE the unit dies)\nTrigger Context:\n-'hostUnit' = The Unit holding this trigger.\n-'attackingUnit' = The unit who attacked hostUnit";
    }
}
