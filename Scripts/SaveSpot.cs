using Godot;
using System;

public partial class SaveSpot : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnSafeZoneEntered(Node2D obj)
	{
		try
		{
			if (obj.Name == "Player" || obj.Name == "PlayerTopDown")
			{
				((Player)obj).InSafeZoneRange = true;
			}
		}
		catch (Exception e)
		{
			GD.Print("Wrong collider " + e);
		}
	}

	public void OnSafeZoneLeft(Node2D obj)
	{
		try
		{
			if (obj.Name == "Player" || obj.Name == "PlayerTopDown")
			{
				((Player)obj).InSafeZoneRange = false;
			}
		}
		catch (Exception e)
		{
			GD.Print("Wrong collider " + e);
		}
	}
}
