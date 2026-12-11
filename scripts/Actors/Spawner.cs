using System;
using System.Data;
using Godot;

namespace Bonnies.scripts.Actors;

[GlobalClass]
public partial class Spawner : Marker2D
{
	[Export] public PackedScene Target { get; set; }
	[Export] public float FrequencySeconds { get; set; } = 5;
	
	private Node2D _spawnLayer; 
	public override void _Ready()
	{
		if (Target == null)
		{
			GD.PushWarning($"{Name}: no Target to spawn.");
			return;
		}
		
		_spawnLayer = GetTree().GetFirstNodeInGroup(Groups.SpawnLayer) as  Node2D ?? throw new NullReferenceException($"{Name}: Could not get spawn layer.");
		var timer = new Timer() {WaitTime =  FrequencySeconds, Autostart = true};
		timer.Timeout += Spawn;
		AddChild(timer);
	}

	private void Spawn()
	{
		var instance = Target.Instantiate<Node2D>();
		instance.GlobalPosition = this.GlobalPosition;
		_spawnLayer.AddChild(instance);
	}
}
