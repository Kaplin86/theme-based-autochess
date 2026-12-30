using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class UnitBoardTextureRect : TextureRect
{
    [Export]
    public UnitResource associatedUnit;

    [Signal]
    public delegate void clickedEventHandler();

    public GlobalAccess global;

    public override void _Ready()
    {
        base._Ready();
        TooltipText = " ";
    }

    public override GodotObject _MakeCustomTooltip(string forText)
    {
        PackedScene tooltipScene = (PackedScene)GD.Load("res://scenes/uiElements/unitDisplay.tscn");
        UnitDisplay unitDisplay = (UnitDisplay)tooltipScene.Instantiate();
        unitDisplay.unit = associatedUnit;
        unitDisplay.global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        unitDisplay.render();
        //unitDisplay.Size = Vector2.Zero;
        return unitDisplay;
    }

    public override void _GuiInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed)
        {
            EmitSignal(SignalName.clicked);
            AcceptEvent();
        }
    }

    public override void _Process(double delta)
    {
        if ((string)GetMeta("currentLoaded") != (string)GetMeta("toPlay"))
        {
            
            var data = global.getThemepackVisualAsset(associatedUnit.themepack,"units/"+associatedUnit.baseName+"/assets/"+GetMeta("toPlay","idle"),2);
            if (data == default)
            {
                SetMeta("toPlay",GetMeta("currentLoaded"));
                return;
            }
            SetMeta("imageData",data);
            SetMeta("currentLoaded",GetMeta("toPlay"));
        }

        Texture = global.extractTextureFromThemepackFile((Resource)GetMeta("imageData"), (bool)GetMeta("loop"), (bool)GetMeta("restartLoop"),associatedUnit.FPS);
        SetMeta("restartLoop",false);
    }


}