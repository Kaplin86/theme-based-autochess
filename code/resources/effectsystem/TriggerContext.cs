using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class TriggerContext : Resource
{
    // Triger context is a set of information passed from a trigger to an action.

    [Export]
    public Dictionary data = [];
    /// KEYS:
    /// hostUnit - Refers to the unit that ran the action. For example, onhit would be the unit that got hit. Synergy effects would lack this.
    /// OnHitTrigger ---
    /// attackingUnit - Refers to the source of the hit.
    
    public void addData(string key, Variant value)
    {
        data[key] = value;
    }

    public Variant getValue(string key)
    {
        return data.GetValueOrDefault(key,false);
    }

}
