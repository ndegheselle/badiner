using System;
using Godot;

namespace Bonnies.scripts.Behaviors;

[GlobalClass]
public partial class ExplodeOnCollision : Node
{
    [Export] public WanderMover Mover;
    [Export] public CharacterBody2D Body { get; set; }
    [Export] public PackedScene ExplosionScene { get; set; }

    private bool _exploded = false;
    public override void _Ready()
    {
        Body ??= GetParent<CharacterBody2D>();
        Mover.Collided += MoverOnCollided;
    }

    private void MoverOnCollided()
    {
        Explode();
    }

    private void Explode()
    {
        if (_exploded) return;
        _exploded = true;

        if (ExplosionScene != null)
        {
            var explosion = ExplosionScene.Instantiate<Node2D>();
            explosion.GlobalPosition = Body.GlobalPosition;
            Body.GetParent().AddChild(explosion);
        }
        
        Body.QueueFree();
    }
}