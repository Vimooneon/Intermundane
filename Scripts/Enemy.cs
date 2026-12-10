using Godot;
using System;
using System.Numerics;
using System.Runtime.InteropServices.Marshalling;

public partial class Enemy : CharacterBody2D
{
    [Export] public int Speed = 300;
	public int direction = 1;
    public bool DamageTakeCooldown = false;

    public bool Alive = true;
    public bool Exhausted = false;

    [Export] public int Health = 100;
    [Export] public double Energy = 5;

    public bool Paralyzed = false;
    
    protected TextureProgressBar hpbar;
    protected TextureProgressBar energybar;

    public void EnemyTakeDamage(int amount, float paralyzed_time)
	{
		if (DamageTakeCooldown)
		{
			return;
		}
		DamageTakeCooldown = true;

		if (Health > amount)
		{
			Health -= amount;
		}
		else
        {
            Health = 0;
            Dissapear();
            return;
		}
        hpbar.Value = Health;
        Paralyzed = true;
        this.GetNode<Godot.Timer>("ParalyzedCooldown").WaitTime = paralyzed_time;
        this.GetNode<Godot.Timer>("ParalyzedCooldown").Start();
		this.GetNode<AnimationPlayer>("AnimationPlayer").Play("TakeDamage");
		
		this.GetNode<Godot.Timer>("DamageCooldown").Start();
	}

    public void DamageCooldownTimerEnd()
    {
        //Engine.TimeScale = 1;
        DamageTakeCooldown = false;
    }

    public void ParalyzedCooldownTimerEnd()
    {
        Paralyzed = false;
    }

    //occurs when enemy is defeated (hp reaches 0)
    public async void Dissapear()
    {
        hpbar.Visible = false;
        energybar.Visible = false;

        Alive = false;
        AnimationPlayer anim = this.GetNode<AnimationPlayer>("AnimationPlayer");
        anim.Play("Dissapear");
        this.Position = new Godot.Vector2((float)(this.Position.X - direction * Speed / 8), this.Position.Y);
        await ToSignal(anim, "animation_finished");
        this.ProcessMode = ProcessModeEnum.Disabled;

        var global = GetNode<Global>("/root/Global");
        var character_id = global.CurrentScene.Name +this.Name;
        global.DefeatedEnemies[character_id] = true;
    }

    public void CheckIfEnemyDefeated()
    {
        var global = GetNode<Global>("/root/Global");
        
        var character_id = global.CurrentScene.Name +this.Name;

        global.DefeatedEnemies.TryAdd(character_id, false);
		if (global.DefeatedEnemies[character_id])
		{
			this.Visible = false;
			this.ProcessMode = ProcessModeEnum.Disabled;
		}
    }

}