using Godot;
using System;

[GlobalClass]
public abstract partial class BaseValueChunk : EffectSystemResource
{
    /// This resource type returns a float
    
    public abstract float calculate(TriggerContext triggerData);
    

}
