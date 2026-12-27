using Godot;
using System;
using System.IO;

public partial class ActionGraphExport : Button
{
    [Export]
    ActionGraphNode root;

    [Export]
    FileDialog fileDialog;

    [Export]
    bool asUnitAbility;

    void _on_pressed()
    {
        fileDialog.Popup();
    }

    void _on_file_dialog_file_selected(string path)
    {
        if (asUnitAbility)
        {
            UnitAbilityResource newResource = new UnitAbilityResource();
            newResource.AbilityAction = ((BaseTrigger)root.associatedResource).action;
            ResourceSaver.Save(newResource,path);
        } else
        {
            ResourceSaver.Save(root.associatedResource,path);
        }
        
    }
}
