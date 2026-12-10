using Godot;
using System;

public partial class GameOverDisplay : Sprite2D
{
	public void GameOver()
	{
		this.Visible = true;
		GetNode<Button>("Button").Disabled = false;
#if (GODOT_WEB)
		GetNode<Button>("Button2").Disabled = false;
#endif
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
