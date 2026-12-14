using Godot;
using System;

public class SkillShield : Skill
{
    public SkillShield(string name, string description) : base(name, description)
    {
        cost = 20;
        relativeCost = true;
    }

    public override void Activate(Player player)
    {
        var global = player.GetNode<Global>("/root/Global");
        duration = global.Energy/20;
        Node2D shield = player.GetNode<Node2D>("SkillShield");
        shield.Visible = true;
        Timer timer = player.GetNode<Timer>("SkillTimer");
        timer.WaitTime = duration;
        timer.Start();
        global.DamageTakeCooldown = true;
        skillActive = true;
    }

    public override void Deactivate(Player player)
    {
        GD.Print("Called");
        var global = player.GetNode<Global>("/root/Global");
        global.DamageTakeCooldown = false;
        Node2D skill = player.GetNode<Node2D>("SkillShield");
        skill.Visible = false;
        skillActive = false;
        Timer timer = player.GetNode<Timer>("SkillReload");
        timer.WaitTime = 10;
        timer.Start();
    }
}