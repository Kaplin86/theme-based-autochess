using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class BoardRenderer : Node2D
{

    [Export]
    Control boardReference;

    Vector2I boardSize;

    Vector2I boardPos;

    GlobalAccess global;

    Godot.Collections.Dictionary<Resource,TextureRect> boardResToNode = [];

    public override void _Ready()
    {
        global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        makeBG("shapes",0);
    }

    public void makeBG(string themepack, int num)
    {
        Control sizing = boardReference;
        boardSize = (Vector2I)sizing.Size;
        boardPos = (Vector2I)sizing.GlobalPosition;


        Dictionary data = (Dictionary)global.getThemepackFileAsDictionary(themepack,"stagedata")[num.ToString()];

        float horizontalImageSize = Math.Abs((float)data.GetValueOrDefault("boardTopX",0) - (float)data.GetValueOrDefault("boardBottomX",0));
        float verticalImageSize = Math.Abs((float)data.GetValueOrDefault("boardTopY",0) - (float)data.GetValueOrDefault("boardBottomY",0));

        TextureRect rect = new TextureRect();
        var stageImageData = global.getThemepackVisualAsset(themepack,"stages/" + num.ToString(),(int)data.GetValueOrDefault("frames",1));
        GetTree().ProcessFrame += () =>
        {
            rect.Texture = global.extractTextureFromThemepackFile(stageImageData);
        };

        float horizontalMult = boardSize.X / horizontalImageSize;
        float verticalMult = boardSize.Y / verticalImageSize;
        rect.Scale = new Vector2(horizontalMult,verticalMult);

        Vector2 newPos = new Vector2((float)data.GetValueOrDefault("boardTopX",0) * horizontalMult,(float)data.GetValueOrDefault("boardTopY",0) * verticalMult);

        rect.GlobalPosition = -newPos + boardPos;
        AddChild(rect);

    }

}
