using Godot;
using Godot.Collections;
using System;
using System.Reflection.Metadata;

public partial class ActionGraphNode : GraphNode
{

    [Export]
    public Resource associatedResource;

    [Export]
   public Dictionary<int,Dictionary> PortToProperty = [];


    public override async void _Ready()
    {
        setup(associatedResource);
    }

    public void setup(Resource res)
    {
        Title = res.GetType().Name;
        PortToProperty = [];
        foreach (Node node in GetChildren())
        {
            node.QueueFree();
        }

        int index = -1;

        if (res is BaseAction)
        {
            Control node = new Control();
            AddChild(node);
            SetSlotEnabledLeft(0,true);
            SetSlotTypeLeft(0,1);
            index += 1;
        }

        
        foreach (Dictionary property in res.GetPropertyList())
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
                    StringName classtype = (StringName)property["class_name"];
                    
                    PortToProperty[index] = property;
                    GD.Print(GetResourceId(classtype));

                }
                
            }
        }
    }

    public int GetResourceId(StringName name)
    {

        if (ClassDB.IsParentClass(name,"BaseTrigger") || name == "BaseTrigger") return 0;

        if (ClassDB.IsParentClass(name,"BaseAction")|| name == "BaseAction") return 1;

        if (ClassDB.IsParentClass(name,"TargetingConfig")|| name == "TargetingConfig") return 2;

        return -1;
    }

    
}
