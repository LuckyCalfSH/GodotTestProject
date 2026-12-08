using Godot;
using System;
using System.Threading.Tasks;

public partial class Main : Node2D
{
	[Export] public PackedScene fruit;

	public bool clickReady = true;
	
	public void SpawnFruit(int type)
	{
		Fruit newFruit = (Fruit)fruit.Instantiate();
		newFruit.SetType(type);
		newFruit.Position = GetViewport().GetMousePosition();
		AddChild(newFruit);
	}

	public override async void _Input(InputEvent @event)
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();
		if (@event.IsActionPressed("click") && clickReady)
		{
		
			//Next event only possible after timer timeout
			clickReady = false;		
			await ToSignal(GetTree().CreateTimer(0.4), SceneTreeTimer.SignalName.Timeout);
			clickReady = true;

			SpawnFruit(rng.RandiRange(0,4));
		}
	}
}
