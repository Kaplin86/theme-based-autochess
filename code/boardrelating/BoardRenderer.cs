using Godot;
using System;

[GlobalClass]
public partial class BoardRenderer : Node2D
{

    GlobalAccess global;

    public override void _Ready()
    {
        global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        makeBG("shapes",0);
    }

    public void makeBG(string themepack, int num)
    {
        TextureRect rect = new TextureRect();
        var stageData = global.getThemepackVisualAsset(themepack,"stages/" + num.ToString(),1);
        GetTree().ProcessFrame += () =>
        {
            GD.Print(global.extractTextureFromThemepackFile(stageData));
            GD.Print(stageData);
            rect.Texture = global.extractTextureFromThemepackFile(stageData);
        };
        AddChild(rect);
    }

}
