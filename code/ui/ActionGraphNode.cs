using Godot;
using Godot.Collections;
using System;
using System.Reflection.Metadata;

public partial class ActionGraphNode : GraphNode
{

    [Export]
    Resource associatedResource;

    [Export]
    Dictionary<int,Dictionary> PortToProperty = [];

    public override async void _Ready()
    {
        setup(associatedResource);
    }

    public void setup(Resource res)
    {
        PortToProperty = [];
        foreach (Node node in GetChildren())
        {
            node.QueueFree();
        }
        if (res is BaseTrigger)
        {
            triggerSetup((BaseTrigger)res);
        }
    }

    public void triggerSetup(BaseTrigger trigger)
    {
        int index = -1;
        foreach (Dictionary property in trigger.GetPropertyList())
        {
            if ( ((PropertyUsageFlags)(int)property["usage"] & PropertyUsageFlags.Editor ) != 0)
            {
                if ( ((PropertyUsageFlags)(int)property["usage"] & PropertyUsageFlags.ScriptVariable ) != 0)
                {
                    index += 1;
                    
                    Label label = new Label();
                    label.Text = (string)property["name"];
                    AddChild(label);
                    
                    SetSlotEnabledRight(index, true);



                }
                
            }
        }
    }
}
