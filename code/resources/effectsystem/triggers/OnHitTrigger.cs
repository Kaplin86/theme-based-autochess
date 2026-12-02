using Godot;
using System;

[GlobalClass]
public partial class OnHitTrigger : BaseTrigger
{
    /// A trigger that runs when the unit possesing it gets hit.
    /// This fires AFTER the unit is hit, but BEFORE the unit dies.
    public override void Fire(TriggerContext input)
    {
        GD.Print("Hiya, name is onhit, and im passing this to my good friend ", action.GetType().Name);
        action.run(input);
    }
}
