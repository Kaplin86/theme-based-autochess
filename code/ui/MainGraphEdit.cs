using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Resources;
using System.Threading.Tasks.Dataflow;
using Godot;
using Godot.Collections;
using Array = Godot.Collections.Array;

[GlobalClass]
[Tool]
public partial class MainGraphEdit : GraphEdit
{

    [ExportToolButton("Update file paths")]
    public Callable FileButton => Callable.From(updateFilepaths);

    [Export]
    public Array<string> filepaths = [];

    public Godot.Collections.Dictionary<int,Array<CSharpScript> > typingToActionResourceList = [];

    public override async void _Ready()
    {
        foreach(var thing in filepaths)
        {
            GD.Print(thing);
            CSharpScript file = (CSharpScript)ResourceLoader.Load(thing);
            int key = GetResourceId(file.GetGlobalName());
            if (!typingToActionResourceList.ContainsKey(key))
            {
                typingToActionResourceList[key] = [];
            }
            typingToActionResourceList[key].Add(file);

        }
        GD.Print(typingToActionResourceList);
    }

    public void updateFilepaths()
    {
        Array<string> subfolders = [
            "code/resources/effectsystem/actions",
            "code/resources/effectsystem/targetingTypes",
            "code/resources/effectsystem/triggers",
            "code/resources/effectsystem/values"
        ];

        filepaths = [];

        foreach (string folder in subfolders)
        {
            DirAccess access = DirAccess.Open("res://"+folder);
            foreach (string file in access.GetFiles())
            {
                if (file.EndsWith(".cs"))
                {
                    filepaths.Add("res://" + folder +"/"+ file);
                }
            }
        }

        NotifyPropertyListChanged();

    }

    public void _on_connection_request(StringName from, int fromport, StringName to, int toport)
    {
        foreach (Dictionary connection in GetConnectionListFromNode(from))
        {
            if ((StringName)connection["from_node"] == from && (int)connection["from_port"] == fromport)
            {
                DisconnectNode((StringName)connection["from_node"], (int)connection["from_port"], (StringName)connection["to_node"], (int)connection["to_port"]);
            }
            
        }


        ConnectNode(from,fromport,to,toport);
        ActionGraphNode fromNode = (ActionGraphNode)GetNode(new NodePath(from));
        ActionGraphNode toNode = (ActionGraphNode)GetNode(new NodePath(to));

        int trueportnum = fromNode.GetOutputPortSlot(fromport);
        Dictionary portdata = fromNode.PortToProperty[trueportnum];
        StringName valueName = (StringName)portdata["name"];
        fromNode.associatedResource.Set(valueName,toNode.associatedResource);
    }

    public void _on_connection_from_empty(StringName from, int fromport, Vector2 release) // i dont actually think this runs anymore after toggling right disconnect
    {
        foreach (Dictionary connection in GetConnectionListFromNode(from))
        {
            if ((StringName)connection["to_node"] == from && (int)connection["to_port"] == fromport)
            {
                DisconnectNode((StringName)connection["from_node"], (int)connection["from_port"], (StringName)connection["to_node"], (int)connection["to_port"]);
                ActionGraphNode fromNode = (ActionGraphNode)GetNode( new NodePath( (string)connection["from_node"] ));
                StringName valueName = (StringName)fromNode.PortToProperty[(int)connection["to_port"]]["name"];
                fromNode.associatedResource.Set(valueName,-1);
            }
            
        }
    }

    public void _on_disconnection_request(StringName from, int fromport, StringName to, int toport)
    {
        DisconnectNode(from,fromport,to,toport);
        ActionGraphNode fromNode = (ActionGraphNode)GetNode(new NodePath(from));
        int realFromPort = fromNode.GetOutputPortSlot(fromport);
        StringName valueName = (StringName)fromNode.PortToProperty[realFromPort]["name"];
        fromNode.associatedResource.Set(valueName,default);
    }

    public void _on_connection_to_empty(StringName from, int fromport, Vector2 release)
    {
        PanelContainer panel = GetNode<PanelContainer>("%NewOption");
        panel.Position = GetGlobalMousePosition();
        panel.Visible = true;

        ActionGraphNode node = GetNodeOrNull<ActionGraphNode>(new NodePath(from));
        if (node == null )
        {
            return;
        }
        int trueportnum = node.GetOutputPortSlot(fromport);
        int type = node.GetSlotTypeRight(trueportnum);
        GD.Print("me when the port is ",fromport, " vs ", trueportnum, " while theres also ", node.PortToProperty.Keys);

        foreach (Node child in GetNode<VBoxContainer>("%OptionContainer").GetChildren()) child.QueueFree();

        foreach (CSharpScript file in typingToActionResourceList[type])
        {
            Button button = new Button();
            button.Text = file.GetGlobalName();
            
            GetNode<VBoxContainer>("%OptionContainer").AddChild(button);

            button.Pressed += async () => {
                
                Resource resource = (Resource)file.New();
                ActionGraphNode newnode = new ActionGraphNode();
                newnode.associatedResource = resource;
                AddChild(newnode);
                newnode.PositionOffset = (GetLocalMousePosition() + ScrollOffset) / Zoom;
                newnode.setup();
                panel.Visible = false;

                _on_connection_request(from,fromport,newnode.Name,0);

                node.associatedResource.Set((StringName)node.PortToProperty[trueportnum]["name"], resource);

            };

        }

    }

    public override void _Process(double delta)
    {
        if (!Engine.IsEditorHint()) {
            if (Input.IsActionJustPressed("click"))
            {
                Control click = GetViewport().GuiGetHoveredControl();
                PanelContainer panel = GetNode<PanelContainer>("%NewOption");
                if (!panel.IsAncestorOf(click))
                {
                    panel.Visible = false;
                }
            }
        }
    }

    public int GetResourceId(StringName name)
    {

        if (isClassDescendant(name,"BaseTrigger")) return 0;

        if (isClassDescendant(name,"BaseAction")) return 1;

        if (isClassDescendant(name,"BaseValueChunk")) return 2;

        if (isClassDescendant(name,"TargetingConfig")) return 3;

        return -1;
    }

    public bool isClassDescendant(StringName childClass, StringName parentClass)
    {
        Array<Dictionary> classList = ProjectSettings.GetGlobalClassList();
        StringName current = childClass;

        while (!string.IsNullOrEmpty(current))
        {
            if (current == parentClass) return true;
            if (ClassDB.ClassExists(current)) return ClassDB.IsParentClass(current,parentClass);

            var entry = classList.FirstOrDefault( c => c["class"].AsStringName() == current);
            if (entry == null) break;
            current = entry["base"].AsStringName();
        }


        return false;

    }

    public void _on_delete_nodes_request(Array<StringName> nodes)
    {
        foreach (StringName node in nodes)
        {
            if (GetConnectionListFromNode(node).Count == 0)
            {
                ActionGraphNode theNode = (ActionGraphNode)GetNode(new NodePath(node));
                theNode.QueueFree();
            }

            foreach (Dictionary connection in GetConnectionListFromNode(node))
            {
                _on_disconnection_request((StringName)connection["from_node"], (int)connection["from_port"], (StringName)connection["to_node"], (int)connection["to_port"]);

            }
        }
    }

    
}
