using System;
using Godot;

namespace Bonnies.scripts;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 300.0f;

	public override void _PhysicsProcess(double delta)
	{
		var direction = Input.GetVector(InputActions.MoveLeft,  InputActions.MoveRight, InputActions.MoveUp, InputActions.MoveDown);
		Velocity = direction * Speed;
		MoveAndSlide();
	}
}
