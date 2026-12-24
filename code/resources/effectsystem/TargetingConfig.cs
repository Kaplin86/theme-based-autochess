using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public abstract partial class TargetingConfig : EffectSystemResource
{
    // This is a type of inputted value into an action to determine the target
    public abstract Array<UnitResource> getTargets(TriggerContext triggerData);
}
