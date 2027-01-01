using Godot;
using System;

public partial class PauseMenuUI : CanvasLayer
{
	private Button SaveButton;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ShowUp()
	{
		this.Visible = true;
		var global = GetNode<Global>("/root/Global");
		Player player = global.GetPlayer();
		SaveButton = GetNode<Button>("Save");
		SaveButton.Disabled = !player.InSafeZoneRange;
		if (player.InSafeZoneRange)
		{
			SaveButton.Text = "Save";
		}
		else
		{
			SaveButton.Text = "Not in save zone";
		}
	}

	public void Unpause()
	{
		var global = GetNode<Global>("/root/Global");
		global.Unpause();
	}

	public void Save()
	{
		var global = GetNode<Global>("/root/Global");
		global.Save();
	}

	public void MainMenu()
	{
		var global = GetNode<Global>("/root/Global");
    	global.GotoMenuScene("res://Scenes/TitleScreen.tscn");
		global.Unpause();
	}
}
