using Godot;
using System;

public partial class Laser : Area2D
{
	[Export] public float Speed { get; set; } = 600.0f;
	[Export] public double Lifetime { get; set; } = 1;
	
	public Vector2 Direction { get; set; }
	
	// Called when the node enters the scene tree for the first time.
	public async override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		await ToSignal(GetTree().CreateTimer(Lifetime), SceneTreeTimer.SignalName.Timeout);
		QueueFree();
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Toad toad)
		{
			toad.Explode();
			QueueFree();
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Rotation = Direction.Angle();
		Position += Direction * Speed * (float)delta;
	}
}
