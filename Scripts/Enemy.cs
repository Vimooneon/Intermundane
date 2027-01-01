using Godot;
using System;
using System.Runtime.InteropServices.Marshalling;

public partial class Enemy : CharacterBody2D
{
    [Export] public int Speed = 300;
    [Export] public float Knockback = 600;
	public Vector2 direction = new Vector2(1, 0);
    public bool ImmuneToDamage = false;
    public bool Alive = true;
    public bool Paralyzed = false;
    public bool Exhausted = false;
    protected bool Detected = false;

    [Export] public int Health = 100;
    [Export] public double Energy = 5;
    
    protected TextureProgressBar hpbar;
    protected TextureProgressBar energybar;

    public void EnemyTakeDamage(int amount, float paralyzed_time, Godot.Vector2 force)
	{
		if (ImmuneToDamage)
		{
			return;
		}
		ImmuneToDamage = true;

        Health -= amount;
		if (Health <= 0)
		{
            Health = 0;
            Dissapear();
            return;
		}
        hpbar.Value = Health;
        Paralysis(paralyzed_time);
		this.GetNode<AnimationPlayer>("AnimationPlayer").Play("TakeDamage");
		ApplyKnockback(force);
		this.GetNode<Godot.Timer>("DamageCooldown").Start();
	}

    public void DamageCooldownTimerEnd()
    {
        //Engine.TimeScale = 1;
        ImmuneToDamage = false;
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
        this.Position = this.Position - direction * Speed / 8;
        await ToSignal(anim, "animation_finished");
        this.ProcessMode = ProcessModeEnum.Disabled;
        this.QueueFree();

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
            this.QueueFree();
		}
    }

    public void ApplyKnockback(Godot.Vector2 force){ //knockback mechanic, pushes enemy to force direction unless it colides with something
        Godot.Vector2 velocity = Velocity;
        velocity.X += force.X;
        velocity.Y += force.Y;
        Velocity = velocity;
    }

    public void Paralysis(float paralyzed_time)
    {
        Paralyzed = true;
        this.GetNode<Godot.Timer>("ParalyzedCooldown").WaitTime = paralyzed_time;
        this.GetNode<Godot.Timer>("ParalyzedCooldown").Start();
    }

    public void OnDetected(Node2D obj)
	{
		try
		{
			if (obj.Name == "Player" || obj.Name == "PlayerTopDown")
			{
				Detected = true;
			}
		}
		catch (Exception e)
		{
			GD.Print("Wrong collider " + e);
		}
	}

	public void OnUndetected(Node2D obj)
	{
		try
		{
			if (obj.Name == "Player" || obj.Name == "PlayerTopDown")
			{
				Detected = false;
			}
		}
		catch (Exception e)
		{
			GD.Print("Wrong collider " + e);
		}
	}
}