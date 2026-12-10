using Godot;
using System;
using System.Threading.Tasks;

public partial class Main : Node2D
{
	[Export] public PackedScene fruit;
	[Export] public Node2D spawnLocation;

	public bool clickReady = true;
	public bool gameOver = false;
	public Fruit nextFruit;
	public Fruit currFruit;

	public Fruit SpawnFruit(int type)
	{
		Fruit newFruit = (Fruit)fruit.Instantiate();
		newFruit.SetType(type);
		newFruit.Position = spawnLocation.Position;
		AddChild(newFruit);
		return newFruit;
	}

	public void CombineFruit(int type, Vector2 position)
	{
		Fruit newFruit = (Fruit)fruit.Instantiate();
		newFruit.SetType(type);
		newFruit.Position = position;
		newFruit.Start();
		CallDeferred("add_child",newFruit);
	}

	public void GameOver()
	{
		gameOver = true;
		GetNode<AudioStreamPlayer>("BG/BGM").Stop();
	}

	public override async void _Input(InputEvent @event)
	{
		RandomNumberGenerator rng = new RandomNumberGenerator();
		var time = Time.GetDatetimeStringFromSystem();
		rng.Seed = (ulong)Time.GetUnixTimeFromDatetimeString(time);
		if (@event.IsActionPressed("click") && clickReady && !gameOver)
		{		
			currFruit.Start();

			//Next event only possible after timer timeout
			clickReady = false;		
			await ToSignal(GetTree().CreateTimer(0.4), SceneTreeTimer.SignalName.Timeout);
			clickReady = true;

			currFruit = SpawnFruit(nextFruit.type);
			nextFruit.SetType(rng.RandiRange(0, 4));
		}
	}
	public override void _Ready()
	{
		currFruit = SpawnFruit(0);
		nextFruit = GetNode<Fruit>("Label/Fruit");
		nextFruit.Start();
		nextFruit.GravityScale = 0.0f;
		nextFruit.SetType(0);
	}
}
