using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Resources;
using System.Security.Cryptography.X509Certificates;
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

    public Array<Dictionary> history = [];
    int currentHistoryIndex = 0;
    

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

    public void addHistoryEntry(Dictionary entry)
    {
        history.Resize(currentHistoryIndex + 1);
        history.Add(entry);
        currentHistoryIndex += 1;
        GD.Print(history);
    }

    public void _on_connection_request(StringName from, int fromport, StringName to, int toport)
    {
        connectMyNodes(from,fromport,to,toport,true);
    }

    public void connectMyNodes(StringName from, int fromport, StringName to, int toport, bool historyBool = false)
    {
        Dictionary newEntry = [];
        newEntry["type"] = "connection";
        newEntry["disconnects"] = new Array();

        foreach (Dictionary connection in GetConnectionListFromNode(from))
        {
            if ((StringName)connection["from_node"] == from && (int)connection["from_port"] == fromport)
            {
                DisconnectNode((StringName)connection["from_node"], (int)connection["from_port"], (StringName)connection["to_node"], (int)connection["to_port"]);
                ((Array)newEntry["disconnects"]).Add(connection);
            }
            
        }


        ConnectNode(from,fromport,to,toport);
        ActionGraphNode fromNode = (ActionGraphNode)GetNode(new NodePath(from));
        ActionGraphNode toNode = (ActionGraphNode)GetNode(new NodePath(to));

        int trueportnum = fromNode.GetOutputPortSlot(fromport);
        Dictionary portdata = fromNode.PortToProperty[trueportnum];
        StringName valueName = (StringName)portdata["name"];
        fromNode.associatedResource.Set(valueName,toNode.associatedResource);
        newEntry["from"] = from;
        newEntry["fromport"] = fromport;
        newEntry["to"] = to;
        newEntry["toport"] = toport;
        if (historyBool) addHistoryEntry(newEntry);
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
        disconnectMyNodes(from,fromport,to,toport,true);
    }
    public void disconnectMyNodes(StringName from, int fromport, StringName to, int toport, bool historyBool = false) {
        Dictionary newEntry = [];
        newEntry["type"] = "disconnect";
        newEntry["from"] = from;
        newEntry["fromport"] = fromport;
        newEntry["to"] = to;
        newEntry["toport"] = toport;

        
        DisconnectNode(from,fromport,to,toport);
        ActionGraphNode fromNode = (ActionGraphNode)GetNode(new NodePath(from));
        int realFromPort = fromNode.GetOutputPortSlot(fromport);
        StringName valueName = (StringName)fromNode.PortToProperty[realFromPort]["name"];
        fromNode.associatedResource.Set(valueName,default);

        if (historyBool) addHistoryEntry(newEntry);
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
                Dictionary newEntry = [];
                newEntry["type"] = "createNode";
                newEntry["node"] = newnode;
                newEntry["from"] = from;
                newEntry["fromport"] = fromport;
                newEntry["fromConnections"] = GetConnectionListFromNode(from);
                addHistoryEntry(newEntry);

                connectMyNodes(from,fromport,newnode.Name,0);

                node.associatedResource.Set((StringName)node.PortToProperty[trueportnum]["name"], resource);

            };

        }

    }

    public override void _Process(double delta)
    {
        if (!Engine.IsEditorHint()) {
            GD.Print(currentHistoryIndex, " vs ", history.Count);
            if (Input.IsActionJustPressed("click"))
            {
                Control click = GetViewport().GuiGetHoveredControl();
                PanelContainer panel = GetNode<PanelContainer>("%NewOption");
                if (!panel.IsAncestorOf(click))
                {
                    panel.Visible = false;
                }
            }
            if (Input.IsActionJustPressed("undo"))
            {
                Dictionary command = history[currentHistoryIndex];
                currentHistoryIndex -= 1;
                if (command != null)
                {
                    undo(command);
                }
                
            }
            if (Input.IsActionJustPressed("redo") && currentHistoryIndex != history.Count - 1)
            {
                currentHistoryIndex += 1;
                Dictionary command = history[currentHistoryIndex];     
                
                GD.Print(command);           
                if (command != null)
                {
                    redo(command);
                }
            }
        }
    }

    public void undo(Dictionary command)
    {
        
        if ((string)command["type"] == "connection")
        {
            disconnectMyNodes((StringName)command["from"], (int)command["fromport"], (StringName)command["to"], (int)command["toport"]);
            GD.Print("command is ", command);
            foreach (Dictionary subcommand in (Array<Dictionary>)command["disconnects"])
            {
                connectMyNodes((StringName)subcommand["from_node"], (int)subcommand["from_port"], (StringName)subcommand["to_node"], (int)subcommand["to_port"]);
            }
            
        }
        if ((string)command["type"] == "disconnect")
        {
            connectMyNodes((StringName)command["from"], (int)command["fromport"], (StringName)command["to"], (int)command["toport"]);
        }
        if ((string)command["type"] == "createNode")
        {
            disconnectALLonnode(((Node)command["node"]).Name);
            RemoveChild((Node)command["node"]);
            foreach (Dictionary subcommand in (Array<Dictionary>)command["fromConnections"])
            {
                connectMyNodes((StringName)subcommand["from_node"], (int)subcommand["from_port"], (StringName)subcommand["to_node"], (int)subcommand["to_port"]);
            }
        }
        if ((string)command["type"] == "massDisconnect")
        {
            foreach (Dictionary subcommand in (Array<Dictionary>)command["connections"])
            {
                connectMyNodes((StringName)subcommand["from_node"], (int)subcommand["from_port"], (StringName)subcommand["to_node"], (int)subcommand["to_port"]);
            }
        }
        if ((string)command["type"] == "deletenode")
        {
            AddChild((Node)command["node"]);
        }
        if ((string)command["type"] == "group")
        {
            foreach (Dictionary subcommand in (Array<Dictionary>)command["subentries"])
            {
                undo(subcommand);
            }
        }
    }

    public void redo(Dictionary command)
    {
        if ((string)command["type"] == "connection")
        {
            connectMyNodes((StringName)command["from"], (int)command["fromport"], (StringName)command["to"], (int)command["toport"]);
        }
        if ((string)command["type"] == "disconnect")
        {
            disconnectMyNodes((StringName)command["from"], (int)command["fromport"], (StringName)command["to"], (int)command["toport"]);
        }
        if ((string)command["type"] == "createNode")
        {
            GD.Print("parent is ", ((Node)command["node"] ).GetParent());
            AddChild((Node)command["node"]);
            GD.Print("command is ", command);
            connectMyNodes((StringName)command["from"], (int)command["fromport"], ((Node)command["node"]).Name, 0);
        }
        if ((string)command["type"] == "deletenode")
        {
            disconnectALLonnode(((Node)command["node"]).Name);
            RemoveChild((Node)command["node"]);
        }
        if ((string)command["type"] == "massDisconnect")
        {
            foreach (Dictionary subcommand in (Array<Dictionary>)command["connections"])
            {
                disconnectMyNodes((StringName)subcommand["from_node"], (int)subcommand["from_port"], (StringName)subcommand["to_node"], (int)subcommand["to_port"]);
            }
        }
        if ((string)command["type"] == "group")
        {
            foreach (Dictionary subcommand in (Array<Dictionary>)command["subentries"])
            {
                redo(subcommand);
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
        Dictionary newEntry = [];
        newEntry["type"] = "group";
        newEntry["subentries"] = new Array<Dictionary>();

        bool deletionmode = true;
        foreach (StringName node in nodes) if (GetConnectionListFromNode(node).Count != 0) deletionmode = false;

        foreach (StringName node in nodes)
        {
            if (deletionmode)
            {
                ActionGraphNode theNode = (ActionGraphNode)GetNode(new NodePath(node));

                Dictionary subentry = [];
                subentry["type"] = "deletenode";
                subentry["node"] = theNode;
                ((Array)newEntry["subentries"]).Add(subentry);

                RemoveChild(theNode);
            } else
            {
                Dictionary subentry = [];
                subentry["type"] = "massDisconnect";
                subentry["node"] = node;
                subentry["connections"] = GetConnectionListFromNode(node);
                ((Array)newEntry["subentries"]).Add(subentry);
                

                disconnectALLonnode(node);
            }
        }
        addHistoryEntry(newEntry);
    }

    public void disconnectALLonnode(StringName node)
    {
        foreach (Dictionary connection in GetConnectionListFromNode(node))
        {
            disconnectMyNodes((StringName)connection["from_node"], (int)connection["from_port"], (StringName)connection["to_node"], (int)connection["to_port"]);

        }
    }

    
}
