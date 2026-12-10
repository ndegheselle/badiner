using System;
using Godot;

namespace Bonnies.scripts.Behaviors;

[GlobalClass]
public partial class AnimatedMovement : Node
{
	[Export] public Sprite2D Target { get; set; }

	[Export] public float AnimationSpeed {get;set;} = 20;
	[Export] public float MaxRotationDegrees {get;set;} = 10;
	[Export] public float MaxOffsetHeight {get;set;} = 200;
	[Export] public float StandardVelocity {get;set;} = 300;
	
	private float _time;
	private CharacterBody2D _body;

	public override void _Ready()
	{
		_body = GetParentOrNull<CharacterBody2D>() ??  throw new NullReferenceException($"{Name}: Parent should be a CharacterBody2D.");
	}
	
	public override void _Process(double delta)
	{
		if (Target  == null || _body == null) return;
		
		float currentRotation = 0;
		float currentOffsetHeight = 0;
		if (_body.Velocity.IsZeroApprox() == false)
		{
			_time += (float)delta * AnimationSpeed;

			// Set the side
			Target.FlipH = _body.Velocity.X < 0;
			
			// Rotation and offset based on velocity
			currentRotation = MathF.Sin(_time) * (_body.Velocity.Length() * MaxRotationDegrees / StandardVelocity);
			currentOffsetHeight = Math.Abs(MathF.Sin(_time)) * -1 * (_body.Velocity.Length() * MaxOffsetHeight / StandardVelocity);
		}
		else _time = 0;

		Target.Offset = new Vector2(0, currentOffsetHeight);
		Target.RotationDegrees = currentRotation;
	}
}
