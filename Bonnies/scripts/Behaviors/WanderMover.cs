using System;
using Godot;

namespace Bonnies.scripts.Behaviors;

[GlobalClass]
public partial class WanderMover : Node
{
    [Signal] public delegate void CollidedEventHandler();
            
    [Export] public CharacterBody2D Body { get; set; }

    [ExportGroup("Movement")]
    [Export] public float Speed { get; set; } = 100f;
    [Export] public float MinWalkTime { get; set; } = 0.5f;
    [Export] public float MaxWalkTime { get; set; } = 2f;

    private float _timer;
    private readonly RandomNumberGenerator _rng = new();
    private Vector2 _direction;
    public override void _Ready()
    {
        Body ??= GetParent<CharacterBody2D>();
        _rng.Randomize();
    }

    public override void _PhysicsProcess(double delta)
    {
        _timer -= (float)delta;
        if (_timer <= 0f)
            StartWalking();
        
        
        Body.Velocity = _direction * Speed;
        if (Body.MoveAndSlide())
        {
            ResetTimer();
            EmitSignal(SignalName.Collided);
        }
    }
    
    private void StartWalking()
    {
        ResetTimer();
        _direction = PickDirection();
    }
    
    private Vector2 PickDirection()
    {
        return Vector2.Right.Rotated(_rng.RandfRange(0f, Mathf.Tau));
    }

    private void ResetTimer()
    {
        _timer = _rng.RandfRange(MinWalkTime, MaxWalkTime);
        _direction = Vector2.Zero;
    }
}