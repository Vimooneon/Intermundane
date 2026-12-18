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
        Node2D shield = (Node2D)player.getNode("SkillShield");
        shield.Visible = true;
        Timer timer = (Timer)player.getNode("SkillTimer");
        timer.WaitTime = duration;
        timer.Start();
        player.DamageTakeCooldown = true;
        skillActive = true;
    }

    public override void Deactivate(Player player)
    {
        player.DamageTakeCooldown = false;
        Node2D skill = (Node2D)player.getNode("SkillShield");
        skill.Visible = false;
        skillActive = false;
        Timer timer = (Timer)player.getNode("SkillReload");
        timer.WaitTime = 10;
        timer.Start();
    }
}