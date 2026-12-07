using Godot;
using System;
using System.IO;

public partial class ActionGraphExport : Button
{
    [Export]
    ActionGraphNode root;

    [Export]
    FileDialog fileDialog;

    void _on_pressed()
    {
        fileDialog.Popup();
    }

    void _on_file_dialog_file_selected(string path)
    {
        ResourceSaver.Save(root.associatedResource,path);
    }
}
