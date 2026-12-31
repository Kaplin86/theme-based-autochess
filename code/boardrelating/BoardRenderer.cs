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

    [Export]
    Control benchContainer;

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
        RandomNumberGenerator random = new RandomNumberGenerator();
        makeBG("shapes",random.RandiRange(0,2));
        boardReference.Resized += updateBoardLayout;
        GetTree().Root.SizeChanged += async () =>
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            updateBoardLayout();
        };
        ((Control)boardReference.GetParent()).Resized += updateBoardLayout;
    }

    double dt = 0.0f;
    public override void _Process(double delta)
    {
        dt += delta;
        runUnitRender();
        runBenchRender();
    }

    public void runBenchRender()
    {
        if (benchContainer.GetChildCount() != gameloopManager.benchsize)
        {
            foreach (Node child in benchContainer.GetChildren()) child.QueueFree();
            for (int i = 0; i < gameloopManager.benchsize; i++)
            {
                TextureRect newnode = new TextureRect();
                newnode.Texture = (Texture2D)GD.Load("res://visualAssets/benchslot.png");
                newnode.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
                newnode.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
                newnode.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;

                AspectRatioContainer aspectRatio = new AspectRatioContainer();
                aspectRatio.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                aspectRatio.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
                benchContainer.AddChild(aspectRatio);
                aspectRatio.AddChild(newnode);
            }
        }

        int index = -1;
        foreach (UnitResource unit in gameloopManager.bench)
        {
            index += 1;
            if (!boardResToNode.ContainsKey(unit))
            {
                setupUnitTexture(unit);
            }
            UnitBoardTextureRect visual = (UnitBoardTextureRect)boardResToNode[unit];
            if (gameloopManager.heldUnit == unit)
            {
                visual.GlobalPosition = visual.GlobalPosition.Lerp(GetGlobalMousePosition() - visual.Size / 2.0f,0.5f);
            } else
            {
                Control targetControl = (Control)benchContainer.GetChildren()[index].GetChildren()[0];
                visual.GlobalPosition = visual.GlobalPosition.Lerp(targetControl.GlobalPosition - (visual.Size / 2.0f) +  (targetControl.Size/2.0f),0.5f);
                visual.ZIndex = 2;
            }
           
        }

        int offset = 1;
        foreach (Node child in benchContainer.GetChildren())
        {
            offset += 1;
            Control box = child.GetChild<Control>(0);
            box. OffsetTransformEnabled = true;
            box.OffsetTransformVisualOnly = false;
            box.OffsetTransformPositionRatio = new Vector2(0, (float)Math.Sin(dt * 2f + offset) * 0.12f);

        }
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

    public bool isGlobalOutOfBoard(Vector2 Gposition)
    {
        Vector2 distFromTopLeft = Gposition - boardPos;

        Vector2 cellSize = (Vector2)boardSize / 10f;
        Vector2I pos = new Vector2I((int)Math.Floor(distFromTopLeft.X / cellSize.X), (int)Math.Floor(distFromTopLeft.Y / cellSize.Y));
        if (pos.X < 0 || pos.X > 9)
        {
            return true;
        }
        if (pos.Y < 0 || pos.Y > 9)
        {
            return true;
        }


        return false;
    }

    public int globalPositionToBenchSlot(Vector2 Gposition)
    {
        int index = -1;
        foreach (AspectRatioContainer aspect in benchContainer.GetChildren())
        {
            index += 1;
            Control properBox = aspect.GetChild<Control>(0);
            if (Gposition > properBox.GlobalPosition && Gposition < (properBox.GlobalPosition + properBox.Size) )
            {
                if (Gposition.Y > properBox.GlobalPosition.Y)
                {
                    return index;
                }
                
            }
        }
        return -1;
    }

    public UnitBoardTextureRect setupUnitTexture(UnitResource unit, bool addchild=true)
    {
        UnitBoardTextureRect visual = new UnitBoardTextureRect();
        visual.global = global;
        visual.associatedUnit = unit;
        visual.MouseFilter = MouseFilterEnum.Stop;
        if(addchild) AddChild(visual);
        

        visual.SetMeta("currentLoaded","");
        visual.SetMeta("toPlay","idle");
        visual.SetMeta("imageData","");
        visual.SetMeta("loop",true);
        visual.SetMeta("restartLoop",true);
        visual.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        visual.Size = boardSize / 15;
        //visual.OffsetTransformEnabled = true;
        //visual.OffsetTransformPositionRatio = -Vector2.One * 0.5f;
        boardResToNode[unit] = visual;
        UnitStatbar newHPBar = (UnitStatbar)healthBar.Instantiate();
        newHPBar.bindedUnit = unit;
        visual.AddChild(newHPBar);
        visual.ZIndex = 2;

        visual.clicked += () => {
            EmitSignal(SignalName.unitClicked,unit);
        };

        return visual;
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
                visual = setupUnitTexture(unit);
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

            if (gameloopManager.bench.Contains(unit))
            {
                GD.Print("bench guy is in unit render...");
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

            }

        }
        engine.resetAnimNotifier = false;
        foreach (UnitResource unit in unseenUnits)
        {
            if (gameloopManager.bench.Contains(unit)) continue;
            if (boardResToNode.ContainsKey(unit))
            {
                boardResToNode[unit].QueueFree();
                boardResToNode.Remove(unit);
            }
            
        }
    }

}
