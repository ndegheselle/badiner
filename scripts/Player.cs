using Godot;
using System;

public partial class Player : CharacterBody2D
{
	private const float _speed = 300.0f;
	private AnimatedSprite2D _animatedSprite;
	private string _facing = "down"; // last direction we moved in

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("visual");
	}

	public override void _PhysicsProcess(double delta)
	{
		var direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * _speed;
		MoveAndSlide();
		UpdateAnimation(direction);
	}

	private static readonly string[] _directions =
	{
		"right", "down_right", "down", "down_left", "left", "up_left", "up", "up_right"
	};

	private void UpdateAnimation(Vector2 direction)
	{
		if (direction == Vector2.Zero)
		{
			// Keep facing the last direction we moved in
			_animatedSprite.Play("idle_" + _facing);
			return;
		}

		// Snap the movement angle to one of 8 directions (Godot's Y axis points down)
		int index = Mathf.PosMod(Mathf.RoundToInt(direction.Angle() / (Mathf.Pi / 4)), 8);
		_facing = _directions[index];
		_animatedSprite.Play("move_" + _facing);
	}
}
