using Godot;
using System;

public partial class Main : Node2D
{
	[Export] public PackedScene fruit;
	
	public void SpawnFruit(int type)
	{
		Fruit newFruit = (Fruit)fruit.Instantiate();
		newFruit.SetType(type);
		newFruit.Position = GetViewport().GetMousePosition();
		AddChild(newFruit);
	}

	public override void _Input(InputEvent @event)
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();
		if (@event.IsActionPressed("click"))
		{
			SpawnFruit(rng.RandiRange(0,4));
		}
	}
}
