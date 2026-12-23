using Godot;
using System;
using Bonnies.scripts.Behaviors;

public partial class Toad : CharacterBody2D
{
	[Export] public ExplodeOnCollision OnCollision { get; set; }

	public void Explode()
	{
		OnCollision.Explode();
	}
}
