using Godot;
using Godot.Collections;
using System;
using System.Threading.Tasks;
using Array = Godot.Collections.Array;


[GlobalClass]
public partial class AutochessEngine : Node
{
    [Export]
    public BoardStateResource boardState;

    public override async void _Ready()
    {
        while (boardState.IsCleared() == -1)
        {  

            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            GD.Print(boardState.ToString());
        }
    }
}
