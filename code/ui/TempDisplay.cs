using Godot;
using System;
using System.IO;

public partial class TempDisplay : Node
{

    [Export]
    Control rotater;

    public override void _Process(double delta)
    {
        rotater.Rotation += (float)(delta * 1.2);
    }

    public void change1()
    {
        GetTree().ChangeSceneToFile("scenes/triggerEditor.tscn");
    }

    public void change2()
    {
        GetTree().ChangeSceneToFile("scenes/main.tscn");
    }
}
