using System;
using Godot;

namespace Bonnies.scripts.Behaviors;

[GlobalClass]
public partial class RandomMovement : Node
{
    [ExportGroup("Movement")]
    [Export] public float Speed { get; set; } = 100f;
    [Export] public float MinWalkTime { get; set; } = 0.5f;
    [Export] public float MaxWalkTime { get; set; } = 2f;
    
    private float _timer;
    private readonly RandomNumberGenerator _rng = new();
    private CharacterBody2D _body;
    private Vector2 _direction;
    public override void _Ready()
    {
        _body = GetParentOrNull<CharacterBody2D>() ??  throw new NullReferenceException($"{Name}: Parent should be a CharacterBody2D.");
        _rng.Randomize();
    }

    public override void _PhysicsProcess(double delta)
    {
        _timer -= (float)delta;
        if (_timer <= 0f)
            StartWalking();
        
        
        _body.Velocity = _direction * Speed;
        _body.MoveAndSlide();
        
        if (_body.GetSlideCollisionCount() > 0)
            ResetTimer();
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