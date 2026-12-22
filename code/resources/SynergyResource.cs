
using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[Tool]
[GlobalClass]
public partial class SynergyResource : Resource
{
    
    [Export]
    public string name = "";
    
    [Export(PropertyHint.MultilineText)]
    public string mainDescription = "";

    [Export]
    public Texture2D icon;

    [Export]
    public Color mainColor;

    [Export]
    public Color secondaryColor;

    [Export]
    public Godot.Collections.Dictionary<int, Godot.Collections.Dictionary<string, Variant> > synergyProperties = [];

    [Export]
    public int newTarget = 0;


    [ExportToolButton("Add New Row")]
    public Callable NewRow => Callable.From(addNewRow);

    public void addNewRow()
    {
        Godot.Collections.Dictionary<string, Variant> dict = new Godot.Collections.Dictionary<string, Variant>();
        dict["title"] = "title for " + newTarget.ToString();
        dict["description"] = "description for " + newTarget.ToString();
        dict["effects"] = new Array<BaseTrigger>();

        synergyProperties[newTarget] = dict;
        
        NotifyPropertyListChanged();
    }

    public int floorValueToHighestTier(int inputVal)
    {
        int highest = 0;
        foreach (int tier in synergyProperties.Keys)
        {
            if (tier >= highest)
            {
                if (inputVal >= tier)
                {
                    highest = tier;
                }
            }
        }
        return highest;
    }


    public override Array<Dictionary> _GetPropertyList()
    {
        var properties = new Array<Dictionary>();

        foreach (int index in synergyProperties.Keys)
        {
            properties.Add(new Dictionary
            {
                {"name", $"{index}/RemoveSynergyMark"},
                {"type", (int)Variant.Type.Callable},
                {"hint", (int)PropertyHint.ToolButton},
                {"hint_string", "Remove Synergy Tier"},
                {"usage", (int)PropertyUsageFlags.Default}
            });

            foreach (string key in synergyProperties[index].Keys)
            {
                properties.Add(new Dictionary
                {
                {"name",$"{index}/{key}"},
                { "type", (int)synergyProperties[index][key].VariantType},
                {"usage", (int)PropertyUsageFlags.Default},
                {"hint_string","BaseTrigger"}
                });

                
            }
            
        }

        return properties;
    }

    public override Variant _Get(StringName property)
    {
        string[] parts = property.ToString().Split("/");

        if (parts.Length != 2) return default;


        if (int.TryParse(parts[0], out int index))
        {
            if (parts[1] == "RemoveSynergyMark")
            {
                return Callable.From(() => RemoveSynergyTier(index));
            }

            if (synergyProperties.ContainsKey(index) && synergyProperties[index].ContainsKey(parts[1]) ) {
                return synergyProperties[index][parts[1]];
            }
        }

        return default;
    }

    public override bool _Set(StringName property, Variant value)
    {
         string[] parts = property.ToString().Split("/");

        if (parts.Length != 2) return false;

        

        if (int.TryParse(parts[0], out int index))
        {
            if (parts[1] == "RemoveSynergyMark")
            {
                return true;
            }


            if (synergyProperties.ContainsKey(index) && synergyProperties[index].ContainsKey(parts[1]) ) {
                synergyProperties[index][parts[1]] = value;
                return true;
            }
        }

        return false;
    }

    public void RemoveSynergyTier(int index)
    {
        if (synergyProperties.ContainsKey(index))
        {
            synergyProperties.Remove(index);
            NotifyPropertyListChanged();
        }
    }

}
