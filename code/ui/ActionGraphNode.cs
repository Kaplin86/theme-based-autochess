using Godot;
using Godot.Collections;
using System;
using System.Data.SqlTypes;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Metadata;

[GlobalClass]
public partial class ActionGraphNode : GraphNode
{

    [Export]
    public Resource associatedResource;

    [Export]
   public Dictionary<int,Dictionary> PortToProperty = [];


    public override async void _Ready()
    {
        setup();
        GD.Print("the result is ", ClassDB.IsParentClass("BaseAction","DamageAction"));
    }

    public void setup()
    {
        Title = associatedResource.GetType().Name;
        PortToProperty = [];
        foreach (Node node in GetChildren())
        {
            node.QueueFree();
        }

        int index = -1;

        if (associatedResource is BaseAction || associatedResource is TargetingConfig || associatedResource is BaseValueChunk)
        {
            SetSlotEnabledLeft(0,true);
            SetSlotTypeLeft(0,GetResourceId( ((Script)associatedResource.GetScript()).GetGlobalName()));
            
        }
       

        
        foreach (Dictionary property in associatedResource.GetPropertyList())
        {
            if ( ((PropertyUsageFlags)(int)property["usage"] & PropertyUsageFlags.Editor ) != 0)
            {
                if ( ((PropertyUsageFlags)(int)property["usage"] & PropertyUsageFlags.ScriptVariable ) != 0)
                {
                    index += 1;
                    
                    Label label = new Label();
                    label.Text = (string)property["name"];
                    label.SizeFlagsHorizontal = SizeFlags.ExpandFill;

                    HBoxContainer inline = new HBoxContainer();

                    AddChild(inline);
                    inline.AddChild(label);
                    
                   

                    if ((int)property["type"] == 24) // resource
                    {
                        SetSlotEnabledRight(index, true);
                        PortToProperty[index] = property;
                        StringName classtype = (StringName)property["class_name"];
                        SetSlotTypeRight(index,GetResourceId(classtype));
                    } else if ((int)property["type"] == 3)
                    {
                        SpinBox newbox = new SpinBox();
                        GD.Print("hint is ",property);
                        
                        if ((int)property["hint"] == 1)
                        {
                            string[] slices = ((string)property["hint_string"]).Split(",");
                            newbox.MinValue = slices[0].ToFloat();
                            newbox.MaxValue = slices[1].ToFloat();
                            newbox.Step = slices[2].ToFloat();
                            newbox.CustomArrowStep = 0.1;
                            
                        }

                        newbox.Value = 0;
                        inline.AddChild(newbox);
                        newbox.ValueChanged += async (double newval) =>
                        {
                            GD.Print("newval is ", newval);
                            associatedResource.Set((StringName)property["name"],Math.Round(newval/newbox.Step, MidpointRounding.AwayFromZero) * newbox.Step);
                        };
                    }
                   
                    //GD.Print("im output slot", index, " and my value is ", GetResourceId(classtype));

                }
                
            }
        }
        if (index == -1)
        {
            AddChild(new Control() );
        }
    }

    public int GetResourceId(StringName name)
    {

        if (isClassDescendant(name,"BaseTrigger")) return 0;

        if (isClassDescendant(name,"BaseAction")) return 1;

        if (isClassDescendant(name,"BaseValueChunk")) return 2;

        if (isClassDescendant(name,"TargetingConfig")) return 3;

        return -1;
    }

    public bool isClassDescendant(StringName childClass, StringName parentClass)
    {
        Array<Dictionary> classList = ProjectSettings.GetGlobalClassList();
        StringName current = childClass;

        while (!string.IsNullOrEmpty(current))
        {
            if (current == parentClass) return true;
            if (ClassDB.ClassExists(current)) return ClassDB.IsParentClass(current,parentClass);

            var entry = classList.FirstOrDefault( c => c["class"].AsStringName() == current);
            if (entry == null) break;
            current = entry["base"].AsStringName();
        }


        return false;

    }

    
}
