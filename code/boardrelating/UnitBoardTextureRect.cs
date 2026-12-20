using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class UnitBoardTextureRect : TextureRect
{
    [Export]
    public UnitResource associatedUnit;

    public override void _Ready()
    {
        base._Ready();
        TooltipText = " ";
    }

    public override GodotObject _MakeCustomTooltip(string forText)
    {
        PackedScene tooltipScene = (PackedScene)GD.Load("res://scenes/uiElements/UnitDisplay.tscn");
        UnitDisplay unitDisplay = (UnitDisplay)tooltipScene.Instantiate();
        unitDisplay.unit = associatedUnit;
        unitDisplay.global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        unitDisplay.render();
        //unitDisplay.Size = Vector2.Zero;
        return unitDisplay;
    }
}