using Godot;
using Stimulation.scripts.Constants;

namespace Stimulation.scripts;

public partial class Player : CharacterBody3D
{
	public const float JumpVelocity = 4.5f;

	[Export] private Node3D _visual;
	[Export] private float _speed = 10;
	
	public override void _PhysicsProcess(double delta)
	{
		Velocity = CalculateVelocity(Velocity, delta);
		if (RotationFromCursor() is float yawn)
			_visual.GlobalRotation = new Vector3(GlobalRotation.X, yawn, GlobalRotation.Z);
		MoveAndSlide();
	}

	/// <returns>The rotation needed to face the cursor.</returns>
	private float? RotationFromCursor()
	{
		var cursorPosition = GetCursorPosition();
		if (cursorPosition == null)
			return null;

		var direction = GlobalPosition.DirectionTo(cursorPosition.Value);
		return Mathf.Atan2(direction.X, direction.Z);
	}
	
	private Vector3 CalculateVelocity(Vector3 velocity, double delta)
	{
		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed(Controls.Jump) && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector(Controls.Left, Controls.Right, Controls.Up, Controls.Down);
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * _speed;
			velocity.Z = direction.Z * _speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, _speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, _speed);
		}
		
		return velocity;
	}
	
	/// <returns>The cursor position on the ground plane.</returns>
	private Vector3? GetCursorPosition()
	{
		Camera3D camera = GetViewport().GetCamera3D();
		Vector2 mousePos = GetViewport().GetMousePosition();

		Vector3 origin = camera.ProjectRayOrigin(mousePos);
		Vector3 direction = camera.ProjectRayNormal(mousePos);

		return new Plane(Vector3.Up, 0).IntersectsRay(origin, direction);
	}
}
