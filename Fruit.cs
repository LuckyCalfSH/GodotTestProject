using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public partial class Fruit : RigidBody2D
{
	[Export] public double sizeRatio = 0.2;
	double[] typeSizes = [1.0,1.25,1.5,2.0,2.5,3.0,4.0,5.0,6.0,7.0,8.0];
	[Export] public int[] typeScores = [1,2,4,8,16,32,64,128,256,512,1024];
	Resource[] typeTextures = [
	GD.Load("res://Textures/DirtGrass.png"),
	GD.Load("res://Textures/Stone.png"),
	GD.Load("res://Textures/Coal.png"),
	GD.Load("res://Textures/Copper.png"),
	GD.Load("res://Textures/Iron.png"),
	GD.Load("res://Textures/Gold.png"),
	GD.Load("res://Textures/Redstone.png"),
	GD.Load("res://Textures/Lapis.png"),
	GD.Load("res://Textures/Emerald.png"),
	GD.Load("res://Textures/Diamond.png"),
	GD.Load("res://Textures/Netherite.png")];
	public int type = 0;
	public bool remainStatic = true;
	public bool justDropped = true;
	public bool fused = false;
	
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

	public void Start()
	{
		remainStatic = false;
		SetCollisionLayerValue(1, true);
		SetCollisionLayerValue(2, false);

		SetCollisionMaskValue(1, true);
		SetCollisionMaskValue(2, false);
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override async void _Process(double delta)
	{
		if(!(GetNode<Main>("/root/Main").gameOver))
		{
			if(remainStatic)
			{
				Vector2 newPos = new Vector2(GetViewport().GetMousePosition().X - Position.X, 0.0f);
				MoveAndCollide(newPos);
				LinearVelocity = new Vector2(0f,0f);
			}
			else if(justDropped)
			{
				await ToSignal(GetTree().CreateTimer(0.4), SceneTreeTimer.SignalName.Timeout);
				justDropped = false;
			}	
		}
		else
		{
			Freeze = true;
		}
		
	}

	private void OnBodyEntered(Node2D body)
	{
		if(body.EditorDescription.Length == 0)
		{
			CollisionShape2D temp = (CollisionShape2D)body.GetChild(1);
			double originalScaleModifier = temp.Scale.X / sizeRatio;
			int bodyType = Array.IndexOf(typeSizes, Math.Round(originalScaleModifier, 3, MidpointRounding.AwayFromZero));
			if(!fused && body.HasSignal("body_entered") && (bodyType == type) && !((Fruit)body).fused)
			{
				((Fruit)body).fused = true;
				fused = true;

				Vector2 diffVec = new Vector2((Math.Max(Position.X, body.Position.X) - Math.Min(Position.X, body.Position.X)) / 2f,(Math.Max(Position.Y, body.Position.Y) - Math.Min(Position.Y, body.Position.Y)) / 2f);
				Vector2 newPos = new Vector2(Math.Min(Position.X, body.Position.X) + diffVec.X,Math.Min(Position.Y, body.Position.Y) + diffVec.Y);
				Main main = GetNode<Main>("/root/Main");

				Score score = main.GetNode<Score>("Score");
				score.AddScore(typeScores[type]);

				AudioStreamPlayer sfx = main.GetNode<AudioStreamPlayer>("SFX");
				sfx.PitchScale = 2.5f - (type * 0.2f);
				sfx.Play();

				body.QueueFree();
				QueueFree();

				if (type < 10)
				{
					main.CombineFruit(type+1, newPos);
				}
			}
		}
	}
}
