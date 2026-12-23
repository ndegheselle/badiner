using Godot;
using System.Threading.Tasks;

namespace Bonnies.scripts.Effects;

public partial class Explosion : Sprite2D
{
	[Export] public double Lifetime { get; set; } = 0.3;

	public override async void _Ready()
	{
		await ToSignal(GetTree().CreateTimer(Lifetime), SceneTreeTimer.SignalName.Timeout);
		QueueFree();
	}
}
