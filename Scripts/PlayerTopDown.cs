using Godot;
using System;

public partial class PlayerTopDown : Player
{
    public const float Speed = 400.0f;
	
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
            facingDirection = PlayerDirection.Right;
        }

        if (direction.X < -1)
        {
            sprite.Animation = "walk_left";
            facingDirection = PlayerDirection.Left;
        }

        if (direction.Y > 1)
        {
            sprite.Animation = "walk_down";
            facingDirection = PlayerDirection.Down;
        }

        if (direction.Y < -1)
        {
            sprite.Animation = "walk_up";
            facingDirection = PlayerDirection.Up;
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

        if (Input.IsActionJustPressed("attack_choice") && !choosingAnAttack)
        {
            var global = GetNode<Global>("/root/Global");
            global.ShowAttack();
            choosingAnAttack = true;
        }

        if (Input.IsActionJustPressed("attack"))
        {
            AttackInFront();
        }

        if (threatSources > 0)
        {
            var global = GetNode<Global>("/root/Global");
            global.PlayerRegainEnergy(5*delta*threatSources);
        }
    }
}
