using Godot;
using System;

public partial class Continue : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (!FileAccess.FileExists("user://savegame.save"))
        {
            Disabled = true; // Error! We don't have a save to load.
        }
		Pressed += buttonPress;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public async void buttonPress()
	{
		var global = GetNode<Global>("/root/Global");
		global.CurrentScene.Name = "Save";
        await global.LoadSave();
	}
}
