using Godot;
using Godot.Collections;

public partial class MainGraphEdit : GraphEdit
{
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
        ActionGraphNode fromNode = (ActionGraphNode)FindChild(from);
        ActionGraphNode toNode = (ActionGraphNode)FindChild(to);

        StringName valueName = (StringName)fromNode.PortToProperty[fromport]["name"];
        GD.Print("before", fromNode.associatedResource.Get(valueName));
        fromNode.associatedResource.Set(valueName,toNode.associatedResource);
        GD.Print("after", fromNode.associatedResource.Get(valueName));
    }

    public void _on_connection_from_empty(StringName from, int fromport, Vector2 release) // i dont actually think this runs anymore after toggling right disconnect
    {
        foreach (Dictionary connection in GetConnectionListFromNode(from))
        {
            if ((StringName)connection["to_node"] == from && (int)connection["to_port"] == fromport)
            {
                DisconnectNode((StringName)connection["from_node"], (int)connection["from_port"], (StringName)connection["to_node"], (int)connection["to_port"]);
                ActionGraphNode fromNode = (ActionGraphNode)FindChild((string)connection["from_node"]);
                StringName valueName = (StringName)fromNode.PortToProperty[(int)connection["to_port"]]["name"];
                fromNode.associatedResource.Set(valueName,-1);
            }
            
        }
    }

    public void _on_disconnection_request(StringName from, int fromport, StringName to, int toport)
    {
        DisconnectNode(from,fromport,to,toport);
        ActionGraphNode fromNode = (ActionGraphNode)FindChild(from);
        StringName valueName = (StringName)fromNode.PortToProperty[fromport]["name"];
        GD.Print("before, ", valueName, "was ", fromNode.associatedResource.Get(valueName));
        fromNode.associatedResource.Set(valueName,-1);
        GD.Print(fromNode.associatedResource," the value of ", valueName, " is now ",fromNode.associatedResource.Get(valueName));
    }

    public void _on_connection_to_empty(StringName from, int fromport, Vector2 release)
    {
        PanelContainer panel = GetNode<PanelContainer>("%NewOption");
        panel.Position = GetGlobalMousePosition();
        panel.Visible = true;
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("click"))
        {
            Control click = GetViewport().GuiGetHoveredControl();
            GD.Print(click);
            PanelContainer panel = GetNode<PanelContainer>("%NewOption");
            if (!panel.IsAncestorOf(click))
            {
                panel.Visible = false;
            }
        }
    }
}
