using Godot;
using System;
using System.ComponentModel;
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

    public GlobalAccess global;

    public override void _Ready()
    {
        base._Ready();
        
    }

    public void render()
    {
        nameLabel.Text = unit.Name;
        rarityLabel.Text = "no raritys yet";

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
        abilityDescription.Text = unit.ability.AbilityDescription;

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
