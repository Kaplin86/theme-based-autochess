using Godot;
using System;
using System.IO;

public partial class TempDisplay : RichTextLabel
{
    [Export]
    AutochessEngine engine;

    [Export]
    Control rotater;

    public override void _Process(double delta)
    {
        Text = engine.boardState.ToString();
        rotater.Rotation += (float)(delta * 1.2);
    }

    public void change()
    {
        GetTree().ChangeSceneToFile("scenes/triggerEditor.tscn");
    }
}
