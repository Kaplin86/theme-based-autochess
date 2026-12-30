using Godot;
using Godot.Collections;
using System;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using Vector2 = Godot.Vector2;

public partial class GameloopManager : Node
{
    [Export]
    AutochessEngine engine;
    GlobalAccess global;

    [Export]
    BoardRenderer boardRenderer;

    [Export]
    public int coins = 10;

    [Export]
    public int benchsize = 7;

    [Export]
    public Array<UnitResource> bench = [];

    public enum state
    {
        ChoosingNode,
        Battle,
        InNode,
    }

    public state currentState = state.ChoosingNode;

    [Export]
    SubViewport sideScreen;

    [Export]
    public string currentThemePack;

    [Export]
    public Control indicator;

    [Export]
    public Control sidebarLockerNode;

    [Export]
    public Button fightButton;

    [Export]
    public Label coinLabel;

    const float nodeSizeRatio = 0.08f;

    public Array<Array<Button>> rowToNodes = [];

    public Dictionary<Button,Array<Button>> treeConnections = [];

    public Button currentNode = null;
    int elapsedNodes = 0;

    public override async void _Ready()
    {
       dotreesetup();
    }

    public async void dotreesetup()
    {
         global = GetNode<GlobalAccess>("/root/GlobalAccessNode");
        Array<Button> ends = makeTree();
        currentNode = ends[0];
        makeTreeConnections(ends[0],ends[1]);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        renderTree();
        engine.AddUnit(global.addedUnits.PickRandom(),new Vector2I(0,9),0);
        engine.AddUnit(global.addedUnits.PickRandom(),new Vector2I(1,9),0);
        engine.AddUnit(global.addedUnits.PickRandom(),new Vector2I(2,9),0);
        //engine.AddUnit(global.addedUnits.PickRandom(),new Vector2I(3,9),0);
        //engine.AddUnit(global.addedUnits.PickRandom(),new Vector2I(4,9),0);
    }

    double dt = 0.0;
    public override async void _Process(double delta)
    {
        indicator.GlobalPosition = indicator.GlobalPosition.Lerp(currentNode.GlobalPosition + currentNode.Size / 2.0f, (float)delta * 3.0f);
        dt += delta;
        indicator.Rotation = (float)Math.Sin(dt * 5) * 0.2f;

        sidebarLockerNode.MoveToFront();
        if (sidebarLockerNode.Visible != (currentState == state.Battle))
        {
            sidebarLockerNode.Visible = currentState == state.Battle;
            if (sidebarLockerNode.Visible == true)
            {
                Tween tween = CreateTween();
                sidebarLockerNode.Modulate = Color.FromHsv(1,0,0,0);
                tween.TweenProperty(sidebarLockerNode,"modulate",Color.FromHsv(1,0,1,1),0.25);
            }
        }

        fightButton.Disabled = !(currentState == state.Battle);
        
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left && !mouseEvent.Pressed)
        {
            if (heldUnit != null)
            {
                if (bench.Contains(heldUnit))
                {
                    if (!boardRenderer.isGlobalOutOfBoard(boardRenderer.GetGlobalMousePosition()))
                    {
                        if (engine.boardState.moveUnitToPointFromBench(heldUnit,boardRenderer.getTileFromGlobal(boardRenderer.GetGlobalMousePosition())))
                        {
                            bench.Remove(heldUnit);
                            engine.fireSynergyUpdate();
                        }
                        
                    }
                    heldUnit = null;

                } else {
                    int benchslot = boardRenderer.globalPositionToBenchSlot(boardRenderer.GetGlobalMousePosition());
                    GD.Print("proposed bench slot is ", benchslot);
                    if (benchslot == -1)
                    {
                        engine.boardState.moveUnitToPoint(heldUnit,boardRenderer.getTileFromGlobal(boardRenderer.GetGlobalMousePosition()));
                        engine.fireSynergyUpdate();
                    } else if (bench.Count != benchsize)
                    {
                        engine.boardState.removeUnit(heldUnit);
                        if (bench.Count > benchslot)
                        {
                            bench.Insert(benchslot,heldUnit);   
                        } else
                        {
                            bench.Add(heldUnit);
                        }
                        engine.fireSynergyUpdate();
                       
                    }
                    heldUnit = null;
                    
                }
                
            }
        }
    }


    public Array<Button> makeTree()
    {
        foreach (Node node in sideScreen.GetChildren())
        {
            if (node is TextureRect || node.Name.ToString().Contains("!"))
            {
               continue; 
            }
            node.QueueFree();
        }

        Button root = makeTreeNode(new Vector2(0.5f,0.9f));
        root.Icon = (Texture2D)GD.Load("visualAssets/treeUI/attackNode.png");
        root.ExpandIcon = true;

        int count = 3;
        int maxwidth = 3;

        float currentY = 0.9f;
        rowToNodes = [];

        for (int row = 0; row < count; row++)
        {

            int rowCount = (int)(GD.Randi() % maxwidth) + 1;

            if (rowCount == 1)
            {
                if (GD.Randf() < 0.5f)
                {
                    rowCount += 1;
                }
            }

            currentY -= 0.20f;

            Array<Button> rowArr = [];

            for (int num = 0; num < rowCount; num++)
            {
                float posePercent = num / (float)Math.Max(1,rowCount - 1);
                if (rowCount == 1) posePercent = 0.5f;
                float offset = (float)Mathf.Lerp(-0.3,0.3,posePercent);
                Button newbutton = makeTreeNode(new Vector2(0.5f + offset,currentY));
                newbutton.Icon = (Texture2D)GD.Load("visualAssets/treeUI/attackNode.png");
                newbutton.ExpandIcon = true;
                rowArr.Add(newbutton);
            }
            rowToNodes.Add(rowArr);
            
        }


        Button end = makeTreeNode(new Vector2(0.5f,0.1f));
        end.Icon = (Texture2D)GD.Load("visualAssets/treeUI/attackNode.png");
        end.ExpandIcon = true;
        end.SetMeta("end",true);
        return [root,end];
    }

    public Button makeTreeNode(Vector2 pos)
    {
        AspectRatioContainer container = new AspectRatioContainer();
        container.SetAnchor(Side.Bottom,pos.Y + nodeSizeRatio / 2);
        container.SetAnchor(Side.Top,pos.Y - nodeSizeRatio / 2);
        container.SetAnchor(Side.Left,pos.X - nodeSizeRatio);
        container.SetAnchor(Side.Right,pos.X + nodeSizeRatio);

        Button newButton = new Button();
        newButton.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        sideScreen.AddChild(container);
        container.AddChild(newButton);
        newButton.Pressed += () =>
        {
            newButtonChosen(newButton);
        };
        return newButton;
    }

    public void makeTreeConnections(Button start, Button end)
    {

        Array<Button> startNodes = [];
        foreach (Button button in rowToNodes[0])
        {
            startNodes.Add(button);
        }
        treeConnections = [];
        treeConnections[start] = startNodes;
        

        foreach (Button button in rowToNodes[rowToNodes.Count - 1])
        {
            treeConnections[button] = [end];
        }

        for (int row = 0; row < rowToNodes.Count - 1;row++)
        {
            int columnCountAfter = rowToNodes[row + 1].Count;
            int columnCountNow = rowToNodes[row].Count;

            Array<Button> eligableNodes = rowToNodes[row+1].Duplicate();

            for (int column = 0; column < rowToNodes[row].Count; column ++)
            {
                Button relevant = rowToNodes[row][column];

                if (columnCountNow == 1 || columnCountAfter == 1)
                {
                    Array<Button> nodes = [];
                    foreach (Button button in rowToNodes[row+1])
                    {
                        nodes.Add(button);
                    }
                    treeConnections[relevant] = nodes;
                }

                if (columnCountNow == 2 && columnCountAfter == 2)
                {
                    Array<Button> nodes = [];
                    nodes.Add(rowToNodes[row+1][column]);
                    if (GD.Randf() <= 0.5f)
                    {
                        nodes.Add(rowToNodes[row+1][ (column + 1)%2]);
                    }
                    treeConnections[relevant] = nodes;
                }

                if (columnCountNow == 2 && columnCountAfter == 3)
                {
                    Array<Button> nodes = [];
                    Array<Button> unusedNodesTemp = rowToNodes[row+1].Duplicate();
                    Button guaranteed = eligableNodes[(int)(column * 2f)];
                    nodes.Add(guaranteed);
                    if (GD.Randf() <= 0.5f)
                    {
                        Button second = unusedNodesTemp[0];
                        nodes.Add(second);
                    }
                    treeConnections[relevant] = nodes;
                }

                if (columnCountNow == 3 && columnCountAfter == 2)
                {
                    Array<Button> nodes = [];
                    Array<Button> unusedNodesTemp = rowToNodes[row+1].Duplicate();
                    if (column == 0 || column == 2)
                    {
                        Button chosen = rowToNodes[row+1][(int)(column * 0.5f)];
                        nodes.Add(chosen);
                        unusedNodesTemp.Remove(chosen);
                    }

                    if (nodes.Count == 0)
                    {
                        Button chosen = unusedNodesTemp.PickRandom();
                        unusedNodesTemp.Remove(chosen);
                        nodes.Add(chosen);
                    }

                    if (GD.Randf() <= 0.5f)
                    {
                        Button chosen = unusedNodesTemp.PickRandom();
                        unusedNodesTemp.Remove(chosen);
                        nodes.Add(chosen);
                    }
                   
                    treeConnections[relevant] = nodes;

                }

                if (columnCountNow == 3 && columnCountAfter == 3) //rework later
                {
                    Array<Button> nodes = [];
                    nodes.Add(rowToNodes[row+1][column]);
                    
                    treeConnections[relevant] = nodes;
                }


            }
        }

        rowToNodes.Add([end]);
    }
    
    public void renderTree()
    {
        foreach (Node child in sideScreen.GetChildren())
        {
            if (child is Line2D)
            {
                child.QueueFree();
            }
        }

        foreach (Button source in treeConnections.Keys)
        {
            foreach (Button target in treeConnections[source])
            {
                Line2D line = new Line2D();
                line.AddPoint(source.GlobalPosition + source.Size / 2.0f);
                line.AddPoint(target.GlobalPosition + target.Size / 2.0f);
                line.ZIndex = -1;
                sideScreen.AddChild(line);
                GetTree().ProcessFrame += () =>
                {
                    if (!IsInstanceValid(source) || !IsInstanceValid(target))
                    {
                        if (!IsInstanceValid(line))
                        {
                            return;
                        }
                        line.QueueFree();
                        return;
                    }
                    line.SetPointPosition(0,source.GlobalPosition + source.Size / 2.0f);
                    line.SetPointPosition(1,target.GlobalPosition + target.Size / 2.0f);
                };
            }
        }
    }

    public void newButtonChosen(Button button)
    {
        int currentRow = returnRowOfTreeNode(currentNode);
        int targetRow = returnRowOfTreeNode(button);

        if (currentState == state.ChoosingNode)
        {
            if (targetRow == currentRow + 1)
            {
                if (treeConnections[currentNode].Contains(button))
                {
                    currentNode = button;
                    doTreeNode(button);
                }
                
            }
        }
        
    }

    public int returnRowOfTreeNode(Node node)
    {
       for (int row = 0; row < rowToNodes.Count;row++)
        {
            if (rowToNodes[row].Contains(node))
            {
                return row;
            }
        }
        return -1;
    }

    public void doTreeNode(Button button)
    {
        if (button.HasMeta("end"))
        {
            dotreesetup();
            return;
        }
        elapsedNodes += 1;
        currentState = state.Battle;
        int count = elapsedNodes;
        RandomNumberGenerator rng = new RandomNumberGenerator();
        while (count > 0)
        {
            Vector2I suggestedPos = new Vector2I(rng.RandiRange(0,9),rng.RandiRange(0,3));
            if (!engine.boardState.unitPositioning.ContainsKey(suggestedPos))
            {
                engine.AddUnit(global.addedUnits.PickRandom(),suggestedPos,1);
                count -= 1;
            }
        }
        
    }


    public UnitResource heldUnit = null;
    public void _on_board_renderer_unit_clicked(UnitResource unit)
    {
        if (heldUnit == null)
        {
            heldUnit = unit;
        }
    }

    public void _on_engine_battle_end() {
        currentState = state.ChoosingNode;
    }
}
