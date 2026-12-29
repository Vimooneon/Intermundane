using Godot;
using System;

public partial class SkillInteraction : Node2D
{
    public int skillDamage;
    public double paralysisDuration;

    private Skill skill;
    private Player player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        var global = GetNode<Global>("/root/Global");
        skill = global.Skills[global.currentSkill];
        player = global.GetPlayer();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnFireInAttackRange(Node2D obj)
    {
        try
        {
            if (skill.skillActive)
            {
                string name = obj.Name;
                if (name.Contains("Enemy") || name.Contains("enemy"))
                {
                    Enemy enmy = (Enemy)obj;
                    enmy.EnemyTakeDamage(skill.damage, skill.paralysisDuration, player.getForce());
                }
            }
        }
        catch (Exception e)
        {
            GD.Print("Wrong collider " + e);
        }
    }
}
