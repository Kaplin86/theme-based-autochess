using Godot;
using Godot.Collections;
using System;

[GlobalClass]
[Tool]
public partial class SynergyElementDisplay : PanelContainer
{

    [ExportToolButton("Render")]
    public Callable NewRow => Callable.From(render);

    [Export]
    public SynergyResource synergy;

    [Export]
    public int currentTier = 0;

    [Export]
    Color mainColor = Color.FromHsv(1,1,1,1);

    [Export]
    Color secondaryColor = Color.FromHsv(0.5f,0.5f,0.5f,1);

    public override async void _Ready()
    {
        
        render();
        TooltipText = " ";
    }

    public void render()
    {
        GetNode<Label>("%Value").Text = currentTier.ToString();
        GetNode<Label>("%Name").Text = synergy.name;

        mainColor = synergy.mainColor;
        secondaryColor = synergy.secondaryColor;

        GetNode<TextureRect>("%Icon").Texture = synergy.icon;

        Array<int> tiers = (Array<int>)synergy.synergyProperties.Keys;
        
        foreach (Node child in  GetNode<Control>("%Tiers").GetChildren()) child.QueueFree();
        
        foreach (int tier in tiers)
        {
            Label newlabel = new Label();
            newlabel.Text = tier.ToString();
            if (tier > currentTier)
            {
                newlabel.Modulate = Color.FromHsv(1,0,0.5f,0.9f);
            }

            GetNode<Control>("%Tiers").AddChild(newlabel);

        }

        Theme.SetColor("font_color","Label",secondaryColor);
        StyleBoxFlat box = (StyleBoxFlat)Theme.GetStylebox("panel","PanelContainer").Duplicate();
        box.BgColor = mainColor;
        AddThemeStyleboxOverride("panel",box);
    }

    public override GodotObject _MakeCustomTooltip(string forText)
    {
        PackedScene tooltipScene = (PackedScene)GD.Load("res://scenes/uiElements/synergyInformationPanel.tscn");
        SynergyInfoDisplay unitDisplay = (SynergyInfoDisplay)tooltipScene.Instantiate();

        unitDisplay.synergy = synergy;
        unitDisplay.rank = currentTier;
        unitDisplay.render();
        GD.Print("hi");
        //unitDisplay.Size = Vector2.Zero;
        return unitDisplay;
    }

}
