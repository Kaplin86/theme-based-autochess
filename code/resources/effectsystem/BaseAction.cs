using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public abstract partial class BaseAction : Resource
{
    /// A base effect is apart of the action pipeline
    /// For example:
    /// Trigger (on hit) -> Damage Action <- Surrounding Target
    /// or
    /// Trigger (on ability usage) -> Damage action using magic stats <- main target
    
    public abstract void run(TriggerContext triggerData);
}
