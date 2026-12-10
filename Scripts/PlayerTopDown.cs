using Godot;
using System;

public partial class PlayerTopDown : Player
{
    public const float Speed = 400.0f;

    public AnimatedSprite2D sprite;
    public Area2D attack;
	
	public override void _Ready()
	{
        sprite = GetNode<AnimatedSprite2D>("Sprite2D");
        attack = GetNode<Area2D>("Scratch");
	}

    public override void _PhysicsProcess(double delta)
    {
        if (!Visible)
        {
            return;
        }
        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        direction = direction.Normalized();
        if (direction != Vector2.Zero)
        {
            direction.X = direction.X * Speed;
            direction.Y = direction.Y * Speed;
        }
        else
        {
            direction.X = Mathf.MoveToward(Velocity.X, 0, Speed / 10);
            direction.Y = Mathf.MoveToward(Velocity.Y, 0, Speed / 10);
        }

        if (direction.X > 1)
        {
            sprite.Animation = "walk_right";
        }

        if (direction.X < -1)
        {
            sprite.Animation = "walk_left";
        }

        if (direction.Y > 1)
        {
            sprite.Animation = "walk_down";
        }

        if (direction.Y < -1)
        {
            sprite.Animation = "walk_up";
        }

        if (direction.X == 0 && direction.Y == 0)
        {
            sprite.Pause();
        }
        else
        {
            sprite.Play();
        }

        Velocity = direction;
        MoveAndSlide();

        if (Input.IsActionJustPressed("attack"))
        {
            AttackInFront();
        }
    }

    public async void AttackInFront()
    {
        //prevents from attacking again if currently executing an attack
        if (attacking || choosingAnAttack)
            return;

        Godot.Vector2 pos = attack.Position;
        
        //offsets the attack based on player's facing direction
        if (sprite.Animation == "walk_right")
        {
            attack.Position = new Godot.Vector2(pos.X + 320, pos.Y);
        }
        if (sprite.Animation == "walk_up")
        {
            attack.Position = new Godot.Vector2(pos.X + 160, pos.Y-160);
        }
        if (sprite.Animation == "walk_down")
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
}
