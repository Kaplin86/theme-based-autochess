using Godot;
using Godot.Collections;
using System;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using Range = Godot.Range;
using Vector2 = Godot.Vector2;

[GlobalClass]
public partial class UnitDisplay : PanelContainer
{
    [Export]
    public UnitResource unit;

    [Export]
    public Label nameLabel;

    [Export]
    public Label rarityLabel;

    [Export]
    public Range hpBar;

    [Export]
    public Range manaBar;

    [Export]
    public Control miscStatContainer;

    [Export]
    public Control synergyContainer;

    [Export]
    public Label abilityName;

    [Export]
    public RichTextLabel abilityDescription;

    [Export]
    public TextureRect unitIcon;

    public GlobalAccess global;

    public override void _Ready()
    {
        base._Ready();
        
    }

    public void render()
    {
        nameLabel.Text = unit.Name;
        rarityLabel.Text = "no raritys yet";

        var supposedTexture = global.getThemepackFileViaLOAD(unit.themepack,"/units/"+unit.baseName+"/assets/portrait",[".png",".jpg",".svg"]);
        if (supposedTexture != default)
        {
            if (supposedTexture is Texture2D)
            {
                unitIcon.Texture = (Texture2D)supposedTexture;
            }
            
        }

        hpBar.Value = unit.HP;
        hpBar.MaxValue = unit.MaxHP;
        ((Label)hpBar.GetChild(0) ).Text = "HP: " + unit.HP.ToString() + " / " + unit.MaxHP.ToString();

        manaBar.Value = unit.Mana;
        manaBar.MaxValue = unit.MaxMana;
        ((Label)manaBar.GetChild(0) ).Text = "MANA: " + unit.Mana.ToString() + " / " + unit.MaxMana.ToString();

        foreach (Control statPanel in miscStatContainer.GetChildren())
        {
            ((Label)statPanel.GetChild(0).GetChild(1)).Text = Math.Round((double)unit.Get(statPanel.Name),3).ToString();
        }

        abilityName.Text = unit.ability.AbilityName;
        abilityDescription.Text = getUnitDescriptionProper(unit.ability,unit);
        if (!Input.IsActionPressed("showCalculations"))
        {
            if (unit.ability.calculationHints.Count != 0)
            {
                abilityDescription.Text += "\n" + "(Hold shift to see calculation)";
            }
            
        }


        foreach (Node node in synergyContainer.GetChildren()) node.QueueFree();

        GD.Print("global is ", global);
        if (global != default)
        {
            foreach (string synergyName in unit.Synergies)
            {
                if (global.addedSynergies.ContainsKey(synergyName))
                {
                    TextureRect newIcon = new TextureRect();
                    newIcon.ExpandMode = TextureRect.ExpandModeEnum.FitWidthProportional;
                    newIcon.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
                    synergyContainer.AddChild(newIcon);
                    newIcon.Texture = global.addedSynergies[synergyName].icon;
                }
            }
        }
        
    }

    public string getUnitDescriptionProper(UnitAbilityResource abilityResource,UnitResource source)
    {
        BaseAction baseAction = abilityResource.AbilityAction;
        
        if (Input.IsActionPressed("showCalculations"))
        {
            string theDesc = abilityResource.AbilityDescription;
            foreach (string key in abilityResource.calculationHints.Keys)
            {
                theDesc = theDesc.Replace(key,abilityResource.calculationHints[key]);
            }
            return theDesc;
        }
        
        Array<Resource> checkingResource = [baseAction];
        Array<Resource> foundResource = [];
        Array<ReporterValueChunk> importantResources = [];

        while (checkingResource.Count != 0)
        {
            Resource inspectingResource = checkingResource.First();
            checkingResource.RemoveAt(0);

            foreach (Dictionary value in inspectingResource.GetPropertyList())
            {
                if ((int)value["type"] == (int)Variant.Type.Object)
                {
                    var val = inspectingResource.Get((StringName)value["name"]);
                    if (val.VariantType != Variant.Type.Nil)
                    {
                        if (inspectingResource.Get((StringName)value["name"]).AsGodotObject() is Resource newres)
                        {
                            if (!checkingResource.Contains(newres) && !foundResource.Contains(newres))
                            {
                                checkingResource.Add(newres);
                                if (newres is ReporterValueChunk repval)
                                {
                                    importantResources.Add(repval);
                                }
                            }
                        }
                    }
                    
                }
            }

            foundResource.Add(inspectingResource);

        }

        GD.Print(importantResources);
        Dictionary<string,string> keytoval = [];
        TriggerContext context = new TriggerContext();
        context.addData("hostUnit",source);
        foreach (ReporterValueChunk repval in importantResources)
        {
            keytoval[repval.key] = ((int)repval.calculate(context)).ToString();
        }

        string finalDesc = abilityResource.AbilityDescription;
        foreach (string key in keytoval.Keys)
        {
            finalDesc = finalDesc.Replace(key,keytoval[key]);
        }

        return finalDesc;
    }

    public override async void _Process(double delta)
    {
        PopupPanel parent = (PopupPanel)GetParent();
        GD.Print(parent);
        GD.Print(parent.Size);
        GD.Print(GetCombinedMinimumSize());
        if (unit != null)
        {
            render();
        }
    }

    
}
