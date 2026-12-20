using Godot;
using Godot.Collections;
using System;

public partial class SynergyInfoDisplay : PanelContainer
{
    
    [Export]
    public SynergyResource synergy;

    [Export]
    public int rank = 0;

    [Export]
    public TextureRect icon;

    [Export]
    public Label name;

    [Export]
    public RichTextLabel mainDesc;

    [Export]
    public RichTextLabel individualDesc;

    public void render()
    {
        icon.Texture = synergy.icon;
        name.Text = synergy.name;
        mainDesc.Text = synergy.mainDescription;

        Array<int> keys = (Array<int>)synergy.synergyProperties.Keys;

        keys.Sort();

        string advancedDesc = "";

        foreach (int tier in keys)
        {
            Dictionary<string, Variant> tierPropertys = synergy.synergyProperties[tier];
            advancedDesc += "[font_size=23]";
            if (tier <= rank) advancedDesc += "[b]";
            advancedDesc += "("+tier.ToString() + ") " + tierPropertys["title"];
            if (tier <= rank) advancedDesc += "[/b]";
            advancedDesc += "[/font_size]";

            advancedDesc += "\n";
            advancedDesc += tierPropertys["description"];
            advancedDesc += "\n";
            advancedDesc += "\n";
        }

        advancedDesc = advancedDesc.TrimEnd('\n');
        individualDesc.Text = advancedDesc;
    }

    public override void _Ready()
    {
        render();
    }
}
