using Godot;
using System;

public partial class DespondencyEnemySideView : Enemy
{
	private Sprite2D sprite2d;

	private RayCast2D ray_right;
	private RayCast2D ray_left;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
		ray_right = this.GetNode<RayCast2D>("RayCastRight");
		ray_left = this.GetNode<RayCast2D>("RayCastLeft");
		sprite2d = this.GetNode<Sprite2D>("Sprite2D");
		hpbar = this.GetNode<TextureProgressBar>("HealthBar");
		energybar = this.GetNode<TextureProgressBar>("EnergyBar");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Alive && !Paralyzed) {

            if (ray_right.IsColliding() && ((Node2D)ray_right.GetCollider()).Name!="Player")
			{
				direction = -1;
				sprite2d.FlipH = false;
			}
			if (ray_left.IsColliding() && ((Node2D)ray_left.GetCollider()).Name != "Player")
			{
				direction = 1;
				sprite2d.FlipH = true;
			}

			Vector2 velocity = Velocity;
			velocity.X = direction * Speed;
			Velocity = velocity;
			MoveAndSlide();

        }else if (Alive && Paralyzed) //knockback mechanic, pushes enemy to opposite direction unless it colides with something
		{
			Vector2 velocity = Velocity;
			velocity.X = -direction * Speed;
			Velocity = velocity;
			MoveAndSlide();
        }
	}
}
