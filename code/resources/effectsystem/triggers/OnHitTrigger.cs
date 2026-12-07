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
}
