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
		CheckIfEnemyDefeated();
		ray_right = this.GetNode<RayCast2D>("RayCastRight");
		ray_left = this.GetNode<RayCast2D>("RayCastLeft");
		sprite2d = this.GetNode<Sprite2D>("Sprite2D");
		hpbar = this.GetNode<TextureProgressBar>("HealthBar");
		energybar = this.GetNode<TextureProgressBar>("EnergyBar");
		direction.X=1;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Alive && !Paralyzed && !Exhausted) {
			if (Detected)
			{
				var global = GetNode<Global>("/root/Global");
				Vector2 currentAgentPosition = GlobalTransform.Origin;
				direction = currentAgentPosition.DirectionTo(global.GetPlayer().Position);
				direction = direction.Normalized();
				Energy -= Math.Abs(direction.X)*delta;
				energybar.Value = Energy;
				if (Energy <= 0) //enemy enters exhausted state when out of energy, and stops moving
				{
					Exhausted = true;
				}
			}else
			{
				if (ray_right.IsColliding())
				{
					direction.X = -1;
				}
				if (ray_left.IsColliding())
				{
					direction.X = 1;
				}
			}
			sprite2d.FlipH = direction.X>0;
            Vector2 velocity = Velocity;
			velocity.X = direction.X * Speed;
			Velocity = velocity;
        }
		MoveAndSlide();
	}
}
