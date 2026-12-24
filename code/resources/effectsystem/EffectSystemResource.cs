using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public abstract partial class EffectSystemResource : Resource
{
    //a resource that all other resources inherit from inside of the action/trigger/value system for global changes.

    public virtual string getDescription()
    {
        return "";
    }
}
