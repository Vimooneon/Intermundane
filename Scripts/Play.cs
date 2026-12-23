using Godot;
using System;

public partial class Play : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Pressed += buttonPress;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void buttonPress()
	{
		var global = GetNode<Global>("/root/Global");
		
		global.InitialiseGame();
        global.GotoScene("res://Scenes/Side_level_1.tscn", true);
	}
}
