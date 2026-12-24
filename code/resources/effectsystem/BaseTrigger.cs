using Godot;
using System;

[GlobalClass]
public abstract partial class BaseTrigger : EffectSystemResource
{
    /// Triggers. Have their own critera, which each need to be hardcoded sadly
    [Export]
    public BaseAction action;

    public abstract void Fire(TriggerContext input);
}
