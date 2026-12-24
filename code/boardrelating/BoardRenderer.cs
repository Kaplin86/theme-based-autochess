using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Vector2 = Godot.Vector2;

[GlobalClass]
public partial class BoardRenderer : Control
{
    [Export]
    AutochessEngine engine;

    [Export]
    Control boardReference;

    [Export]
    GameloopManager gameloopManager;

    [Export]
    PackedScene healthBar;

    [Export]
    ColorRect extracolor;

    Vector2I boardSize;

    Vector2I boardPos;

    GlobalAccess global;

    Dictionary bgdata;
    TextureRect bgText;

    Godot.Collections.Dictionary<UnitResource,TextureRect> boardResToNode = [];

    [Signal]
    public delegate void unitClickedEventHandler(UnitResource unit);


    public override async void _Ready()
    {
        global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        makeBG("shapes",2);
        boardReference.Resized += updateBoardLayout;
        GetTree().Root.SizeChanged += async () =>
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            updateBoardLayout();
        };
        ((Control)boardReference.GetParent()).Resized += updateBoardLayout;
    }

    public override void _Process(double delta)
    {
        runUnitRender();
    }


    public void makeBG(string themepack, int num)
    {
        Control sizing = boardReference;
        boardSize = (Vector2I)sizing.Size;
        boardPos = (Vector2I)sizing.GlobalPosition;

        bgdata = (Dictionary)global.addedBackgrounds[themepack][num.ToString()];

        float horizontalImageSize = Math.Abs((float)bgdata.GetValueOrDefault("boardTopX",0) - (float)bgdata.GetValueOrDefault("boardBottomX",0));
        float verticalImageSize = Math.Abs((float)bgdata.GetValueOrDefault("boardTopY",0) - (float)bgdata.GetValueOrDefault("boardBottomY",0));

        bgText = new TextureRect();
        var stageImageData = global.getThemepackVisualAsset(themepack,"stages/" + num.ToString(),(int)bgdata.GetValueOrDefault("frames",1));
        GetTree().ProcessFrame += () =>
        {
            bgText.Texture = global.extractTextureFromThemepackFile(stageImageData,true,false, (float)bgdata.GetValueOrDefault("fps",1));
            //GD.Print("im background, and im using ", stageImageData, " which gives ", global.extractTextureFromThemepackFile(stageImageData));
        };

        float horizontalMult = boardSize.X / horizontalImageSize;
        float verticalMult = boardSize.Y / verticalImageSize;
        bgText.Scale = new Vector2(horizontalMult,verticalMult);

        Vector2 newPos = new Vector2((float)bgdata.GetValueOrDefault("boardTopX",0) * horizontalMult,(float)bgdata.GetValueOrDefault("boardTopY",0) * verticalMult);

        bgText.GlobalPosition = -newPos + boardPos;
        bgText.Name = "BG";
        bgText.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(bgText);

        extracolor.Color = Color.FromString((string)bgdata.GetValueOrDefault("extracolor","FFFFFF"),Color.FromHsv(1,0,0,1));

    }

    public void updateBoardLayout()
    {
        Control sizing = boardReference;
        boardSize = (Vector2I)sizing.Size;
        boardPos = (Vector2I)sizing.GlobalPosition;
        GD.Print(boardPos);
        
        float horizontalImageSize = Math.Abs((float)bgdata.GetValueOrDefault("boardTopX",0) - (float)bgdata.GetValueOrDefault("boardBottomX",0));
        float verticalImageSize = Math.Abs((float)bgdata.GetValueOrDefault("boardTopY",0) - (float)bgdata.GetValueOrDefault("boardBottomY",0));

        float horizontalMult = boardSize.X / horizontalImageSize;
        float verticalMult = boardSize.Y / verticalImageSize;

        bgText.Scale = new Vector2(horizontalMult,verticalMult);

        Vector2 newPos = new Vector2((float)bgdata.GetValueOrDefault("boardTopX",0) * horizontalMult,(float)bgdata.GetValueOrDefault("boardTopY",0) * verticalMult);
        bgText.GlobalPosition = -newPos + boardPos;

    }

    public Vector2I getTileFromGlobal(Vector2 Gposition)
    {
        Vector2 distFromTopLeft = Gposition - boardPos;

        Vector2 cellSize = (Vector2)boardSize / 10f;
        Vector2I pos = new Vector2I(Math.Clamp((int)Math.Floor(distFromTopLeft.X / cellSize.X),0,9), Math.Clamp((int)Math.Floor(distFromTopLeft.Y / cellSize.Y),0,9));

        return pos;
    }

    public void runUnitRender()
    {
        Array<UnitResource> unseenUnits = (Array<UnitResource>)boardResToNode.Keys;
        foreach (UnitResource unit in engine.boardState.unitPositioning.Values)
        {


            Vector2I pos = engine.boardState.PositionOfUnit(unit);

            UnitBoardTextureRect visual;

            if (!boardResToNode.ContainsKey(unit))
            {
                visual = new UnitBoardTextureRect();
                visual.associatedUnit = unit;
                visual.MouseFilter = MouseFilterEnum.Stop;
                AddChild(visual);
                

                visual.SetMeta("currentLoaded","");
                visual.SetMeta("toPlay","idle");
                visual.SetMeta("imageData","");
                visual.SetMeta("loop",true);
                visual.SetMeta("restartLoop",true);
                GetTree().ProcessFrame += () =>
                {
                    if (!IsInstanceValid(visual)) return;
                    if ((string)visual.GetMeta("currentLoaded") != (string)visual.GetMeta("toPlay"))
                    {
                        
                        var data = global.getThemepackVisualAsset(unit.themepack,"units/"+unit.baseName+"/assets/"+visual.GetMeta("toPlay","idle"),2);
                        if (data == default)
                        {
                            GD.Print("couldnt find", unit.GetMeta("toPlay","idle"));
                            visual.SetMeta("toPlay",visual.GetMeta("currentLoaded"));
                            return;
                        }
                        visual.SetMeta("imageData",data);
                        visual.SetMeta("currentLoaded",visual.GetMeta("toPlay"));
                    }

                    visual.Texture = global.extractTextureFromThemepackFile((Resource)visual.GetMeta("imageData"), (bool)visual.GetMeta("loop"), (bool)visual.GetMeta("restartLoop"),unit.FPS);
                    visual.SetMeta("restartLoop",false);
                };

                visual.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
                visual.Size = boardSize / 15;
                //visual.OffsetTransformEnabled = true;
                //visual.OffsetTransformPositionRatio = -Vector2.One * 0.5f;
                boardResToNode[unit] = visual;
                UnitStatbar newHPBar = (UnitStatbar)healthBar.Instantiate();
                newHPBar.bindedUnit = unit;
                visual.AddChild(newHPBar);

                visual.clicked += () => {
                    EmitSignal(SignalName.unitClicked,unit);
                };
            }

            Vector2 cellSize = (Vector2)boardSize / 10f;

            Vector2 realPos = boardPos + pos * cellSize + cellSize / 2;
            TextureRect vis = boardResToNode[unit];
            
            if (gameloopManager.heldUnit == unit)
            {
                vis.GlobalPosition = vis.GlobalPosition.Lerp(GetGlobalMousePosition() - vis.Size / 2.0f,0.5f);
            } else
            {
                vis.GlobalPosition = vis.GlobalPosition.Lerp(realPos - vis.Size / 2.0f,0.5f);
            }
            
            if (unseenUnits.Contains(unit)) unseenUnits.Remove(unit);

            if (unit.lastAction == UnitResource.actionContext.idle || engine.boardState.IsCleared() != -1)
            {
                vis.SetMeta("toPlay","idle");
                vis.SetMeta("loop",true);
            } else if (unit.lastAction == UnitResource.actionContext.attack)
            {
                Vector2I direction = engine.boardState.PositionOfUnit(unit) - engine.boardState.PositionOfUnit(unit.target);
                //the final string must be "Lattack", "LU" attack, or just "U"
                string chosenAnim = "";
                if (direction.X != 0 && direction.X > 0)
                {
                    chosenAnim += "L";

                    
                } else if  (direction.X != 0 && direction.X < 0)
                {
                    chosenAnim += "R";
                } 

                if (direction.Y > 0)
                {
                    chosenAnim += "U"; 
                } else if (direction.Y < 0)
                {
                    chosenAnim += "D";    
                }
                
                string finalAnim = chosenAnim;
                int frames = (int)unit.Get(finalAnim+"attack_animLength");
                if (frames == 0)
                {
                    finalAnim = chosenAnim.Remove(1,1);
                    frames = (int)unit.Get(finalAnim+"attack_animLength");
                }

                vis.SetMeta("toPlay",finalAnim+"attack");
                vis.SetMeta("loop",false);
                
                if (engine.resetAnimNotifier)
                {
                    vis.SetMeta("restartLoop",true);
                }

                GD.Print("playing", finalAnim, " attack", " with a framecount of ", frames);
            }

        }
        engine.resetAnimNotifier = false;
        foreach (UnitResource unit in unseenUnits)
        {
            if (boardResToNode.ContainsKey(unit))
            {
                boardResToNode[unit].QueueFree();
                boardResToNode.Remove(unit);
            }
            
        }
    }

}
