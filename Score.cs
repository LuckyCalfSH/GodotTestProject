using Godot;
using System;

public partial class Score : Label
{
    private int score = 0;
    private void UpdateScore()
    {
        GetNode<Label>("Points").Text = score.ToString();        
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        UpdateScore();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
