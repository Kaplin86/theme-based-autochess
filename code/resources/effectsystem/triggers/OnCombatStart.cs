using Godot;
using System;

[GlobalClass]
public partial class OnCombatStart : BaseTrigger
{
    /// A trigger that runs when combat begins
    /// This fires in order of general unit order, not predictable.
    public override void Fire(TriggerContext input)
    {
        action.run(input);
    }
}
