using System;
using Godot;

namespace Bonnies.scripts.Behaviors;

[GlobalClass]
public partial class ExplodeOnCollision : Node
{
    private CharacterBody2D _body;
    public override void _Ready()
    {
        _body = GetParentOrNull<CharacterBody2D>() ?? throw new NullReferenceException($"{Name}: Parent should be a CharacterBody2D.");
    }
    
    public override void _PhysicsProcess(double delta)
    {
        if (_body.GetSlideCollisionCount() > 0)
            Explode();
    }

    private void Explode()
    {
        _body.QueueFree();
    }
}