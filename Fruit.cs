using Godot;
using System;
using System.Diagnostics;

public partial class Fruit : RigidBody2D
{
	[Export] public double sizeRatio = 1.0/3.0;
	double[] typeSizes = [1.0,1.25,1.5,2.0,2.5,3.0,4.0,5.0,6.0,8.0,10.0];
	Resource[] typeTextures = [
	GD.Load("res://Textures/test01.png"),
	GD.Load("res://Textures/test02.png"),
	GD.Load("res://Textures/test03.png"),
	GD.Load("res://Textures/test04.png"),
	GD.Load("res://Textures/test05.png"),
	GD.Load("res://Textures/test06.png"),
	GD.Load("res://Textures/test07.png"),
	GD.Load("res://Textures/test08.png"),
	GD.Load("res://Textures/test09.png"),
	GD.Load("res://Textures/test10.png"),
	GD.Load("res://Textures/test11.png")];
	int type = 0;
	
	public void SetType(int t)
	{
		type = t;
		CollisionShape2D shape = GetNode<CollisionShape2D>("CollisionShape2D");
		Vector2 newScale = new Vector2((float)(typeSizes[t] * sizeRatio),(float)(typeSizes[t] * sizeRatio));
		shape.Scale = newScale;

		Sprite2D sprite = GetNode<Sprite2D>("Sprite2D");
		sprite.Scale = newScale;
		sprite.Texture = (Texture2D)typeTextures[t];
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
