using Godot;
using System;

public class SkillFireDash : Skill
{
    public SkillFireDash(string name, string description) : base(name, description)
    {
        damage = 50;
        duration = 0.8;
        cost = 50;
    }

    private float fireSpeedBoost = 900f;

    public override void Activate(Player player)
    {
        Node2D fire = player.GetNode<Node2D>("SkillFire");
        fire.Visible = true;
        Timer timer = player.GetNode<Timer>("SkillTimer");
        timer.WaitTime = duration;
        timer.Start();
        Vector2 velocity = player.Velocity;
        if (player.facingDirection == Player.PlayerDirection.Right)
        {
            velocity.X += fireSpeedBoost;
        } else if (player.facingDirection == Player.PlayerDirection.Left)
        {
            velocity.X -= fireSpeedBoost;
        } else if (player.facingDirection == Player.PlayerDirection.Up)
        {
            velocity.Y -= fireSpeedBoost;
        } else if (player.facingDirection == Player.PlayerDirection.Down)
        {
            velocity.Y += fireSpeedBoost;
        }
        player.Velocity = velocity;
        player.MoveAndSlide();
        player.DisableCollision();
        skillActive = true;
    }

    public override void Deactivate(Player player)
    {
        Node2D skill = player.GetNode<Node2D>("SkillFire");
        skill.Visible = false;
        player.EnableCollision();
        skillActive = false;
        Timer timer = player.GetNode<Timer>("SkillReload");
        timer.WaitTime = 5;
        timer.Start();
    }
}