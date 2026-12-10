using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;

public partial class GameOverArea : Area2D
{
	[Signal]public delegate void GameOverEventHandler();

	public IEnumerable<Node2D> overlappingBodies = [];
	// Called when the node enters the scene tree for the first time.
	public override void _PhysicsProcess(double delta)
	{
		for(int i = 0; i < overlappingBodies.Count(); ++i)
		{
			Fruit obj = (Fruit)overlappingBodies.ElementAt(i);
			if(IsInstanceValid(obj) && !obj.justDropped && obj.LinearVelocity.LengthSquared() < 0.5)
			{
				GetNode<Sprite2D>("CautionBG").Visible = true;
				GetNode<Timer>("CautionBG/Timer").Start();
			}
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Input.IsActionPressed("end"))
		{
			EmitSignal(SignalName.GameOver);
		}
	}

	public void OnTimerTimeout()
	{
		EmitSignal(SignalName.GameOver);
		SetPhysicsProcess(false);
	}

	private void OnBodyEntered(Node2D body)
	{
		if(body.HasMethod("SetType"))
		{
			var newArray = overlappingBodies.Append(body);
			overlappingBodies = newArray;
		}
	}

	private void OnBodyExited(Node2D body)
	{
		IEnumerable<Node2D> newArray = [];
		var temp = newArray;
		for(int i = 0; i < overlappingBodies.Count(); ++i)
		{
			if(overlappingBodies.ElementAt(i) == body)
			{
				continue;
			}
			temp = newArray.Append(overlappingBodies.ElementAt(i));
		}
		overlappingBodies = temp;
		GetNode<Sprite2D>("CautionBG").Visible = false;
	}
}
