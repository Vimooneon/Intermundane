using Godot;
using System;

public partial class Player : CharacterBody2D
{
    public bool attacking = false;
    public bool choosingAnAttack = false;

    public bool reloadingSkill = false;

    private int attackDamage = 34;
    private float paralysisDuration = 0.4f;

    protected AnimatedSprite2D sprite;
    public Area2D attack;
    protected AnimationPlayer animationPlayer;
    protected Timer damageTimer;

    public bool DamageTakeCooldown = false;

    public enum PlayerDirection
    {
        Right,
        Left,
        Up,
        Down
    }

    public PlayerDirection facingDirection = PlayerDirection.Left;

    public int threatSources = 0;

    public override void _Ready()
    {
        sprite = GetNode<AnimatedSprite2D>("Sprite2D");
        attack = GetNode<Area2D>("Scratch");
        animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        damageTimer = GetNode<Timer>("DamageCooldown");
    }

    public void AttackingPhysicsProcess(double delta)
    {
        if (Input.IsActionJustPressed("attack"))
        {
            AttackInFront();
        }

        if (Input.IsActionJustPressed("attack_choice") && !choosingAnAttack)
        {
            var global = GetNode<Global>("/root/Global");
            global.ShowAttack();
            choosingAnAttack = true;
        }

        if (threatSources > 0)
        {
            var global = GetNode<Global>("/root/Global");
            global.PlayerRegainEnergy(10*delta);
        }
    }

    public void ApplyKnockback(Godot.Vector2 force){
        Godot.Vector2 velocity = Velocity;
        velocity.X += force.X;
        velocity.Y += force.Y;
        Velocity = velocity;
    }

    public void DamageCooldown(){
        if (animationPlayer.HasAnimation("TakeDamage")) {
            animationPlayer.Play("TakeDamage");
        }
        damageTimer.Start();
    }

    public void OnScratchInAttackRange(Node2D obj)
    {
        try
        {
            if (attacking)
            {
                string name = obj.Name;
                if (name.Contains("Enemy") || name.Contains("enemy"))
                {
                    Enemy enmy = (Enemy)obj;
                    enmy.EnemyTakeDamage(attackDamage, paralysisDuration);
                }
            }
        }
        catch (Exception e)
        {
            GD.Print("Wrong collider " + e);
        }
    }

    public void DamageCooldownTimerEnd()
    {
        DamageTakeCooldown = false;
        EnableCollision();
    }

    public async void AttackInFront()
    {
        //prevents from attacking again if currently executing an attack
        if (attacking || choosingAnAttack)
            return;

        Godot.Vector2 pos = attack.Position;
        
        //offsets the attack based on player's facing direction
        if (facingDirection == PlayerDirection.Right)
        {
            attack.Position = new Godot.Vector2(pos.X + 320, pos.Y);
        } else if (facingDirection == PlayerDirection.Up)
        {
            attack.Position = new Godot.Vector2(pos.X + 160, pos.Y-160);
        } else if (facingDirection == PlayerDirection.Down)
        {
            attack.Position = new Godot.Vector2(pos.X + 160, pos.Y+160);
        }

        attacking = true;
        attack.Visible = true;
        var anim = attack.GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        anim.Frame = 0;
        anim.Play();
        await ToSignal(anim, "animation_finished");
        attack.Visible = false;
        attacking = false;
        attack.Position = new Godot.Vector2(pos.X, pos.Y); //resets attack offset
    }

    public void DisableCollision()
    {
        SetCollisionLayerValue(2, false);
        SetCollisionMaskValue(2, false);
    }

    public void EnableCollision()
    {
        SetCollisionLayerValue(2, true);
        SetCollisionMaskValue(2, true);
    }

    public void SkillTimerEnd()
    {
        reloadingSkill = true;
        var global = GetNode<Global>("/root/Global");
        global.Skills[global.currentSkill].Deactivate(this);
    }

    public void SkillReload()
    {
        reloadingSkill = false;
    }

    public void DangerZoneEntered(Node2D obj)
    {
        try
        {
            string name = obj.Name;
            //GD.Print("Threats: " + threatSources + " Name: " + name);
            if (name.Contains("Enemy") || name.Contains("enemy"))
            {
                threatSources++;
            }
        }
        catch (Exception e)
        {
            GD.Print("Wrong collider " + e);
        }
    }

    public void DangerZoneLeft(Node2D obj)
    {
        try
        {
            string name = obj.Name;
            if (name.Contains("Enemy") || name.Contains("enemy"))
            {
                threatSources--;
            }
        }
        catch (Exception e)
        {
            GD.Print("Wrong collider " + e);
        }
    }

    public virtual Node getNode(string name)
    {
        return GetNode<Node>(name);
    }
}