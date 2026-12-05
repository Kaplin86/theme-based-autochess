using Godot;
using System;

public partial class ActionGraphExport : Button
{
    [Export]
    ActionGraphNode root;

    void _on_pressed()
    {
        ResourceSaver.Save(root.associatedResource,"res://testing/new.tres");
    }
}
