using Godot;
using System;

public partial class KeyGreen : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        var global = GetNode<Global>("/root/Global");
        global.RemoveOnMap.TryAdd("KeyGreen", false);
        if (global.RemoveOnMap["KeyGreen"])
        {
            this.Visible = false;
            this.ProcessMode = ProcessModeEnum.Disabled;
            this.QueueFree();
        }
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void KeyCollected(Node2D obj)
    {
        try
        {
            if (obj.Name == "Player" || obj.Name == "PlayerTopDown")
            {
                CollectKey();
            }
        }
        catch (Exception e)
        {
            GD.Print("Wrong collider " + e);
        }

    }

    private async void CollectKey()
	{
		var global = GetNode<Global>("/root/Global");
        global.Inventory["KeyGreen"].add();
        global.RemoveOnMap["KeyGreen"] = true;
        AnimationPlayer anim = this.GetNode<AnimationPlayer>("AnimationPlayer");
        anim.Play("KeyPickup");
        await ToSignal(anim, "animation_finished");
        this.ProcessMode = ProcessModeEnum.Disabled;
        this.QueueFree();
    }
}
