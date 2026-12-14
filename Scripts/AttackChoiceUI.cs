using Godot;
using System;

public partial class AttackChoiceUI : CanvasLayer
{
	private TextureProgressBar timebar;
	public int maxTimeLeft = 400;
	public int timeLeft = 400;
	
	private Timer reloadTimer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        timebar = GetNode<TextureProgressBar>("ThinkFast");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
    {
        if (timeLeft > 0)
        {
			timeLeft -= (int)(200 * delta / Engine.TimeScale);
			timebar.Value = timeLeft;
        }
        else
        {
			HideUI();
        }


		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		GD.Print(direction.X + " " + direction.Y);
        if (direction.X == 1)
        {
            HealPlayer();
        } else if (direction.X == -1)
        {
            SkillFire();
        } else if (direction.Y == 1)
        {
            SkillShield();
        } else if (direction.Y == -1)
        {
            //To Do
        }
    }

	public void HideUI()
	{
		var global = GetNode<Global>("/root/Global");
		global.resetAttack();
	}


	public void ShowUp()
	{
		timeLeft = maxTimeLeft;
		ProcessMode = ProcessModeEnum.Inherit;
		this.Visible = true;
	}
	
	public void HealPlayer()
	{
		var global = GetNode<Global>("/root/Global");
		global.PlayerHeal(20);
		global.resetAttack();
		
	}

	public void SkillShield()
	{
		var global = GetNode<Global>("/root/Global");
		global.currentSkill="Shield";
		global.PlayerUseSkill();
		global.resetAttack();
	}

	public void SkillFire()
	{
		var global = GetNode<Global>("/root/Global");
		global.currentSkill="Fire";
		global.PlayerUseSkill();
		global.resetAttack();
	}
}
