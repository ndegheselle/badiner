using System;
using Godot;

namespace Bonnies.scripts;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300.0f;
	[Export] public float FireRate { get; set; } = 0.6f;
	[Export] public PackedScene Laser { get; set; }
	
	private double _cooldown;
	private Vector2 _shootDirection;
	public override void _PhysicsProcess(double delta)
	{
		_cooldown -= delta;
		var direction = GetDirection();
		if (direction.IsZeroApprox() == false)
			_shootDirection = direction;
		
		if (Input.IsActionPressed(InputActions.Shoot) && _cooldown <= 0.0f)
			Shoot(direction);
		
		Velocity = direction * Speed;
		MoveAndSlide();
	}

	private Vector2 GetDirection()
	{
		return Input.GetVector(InputActions.MoveLeft,  InputActions.MoveRight, InputActions.MoveUp, InputActions.MoveDown);
	}

	private void Shoot(Vector2 direction)
	{
		var laser = Laser.Instantiate<Laser>();
		laser.GlobalPosition = GlobalPosition;
		laser.Direction = _shootDirection;
		GetTree().GetCurrentScene().AddChild(laser);
		_cooldown = FireRate;
	}
}
