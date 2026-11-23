using Godot;
using System;

public partial class Enemy : CharacterBody3D
{
	public const float Speed = 5.0f;
	public float DetectionRange = 10.0f;
	public Player player;


	public override void _Ready()
	{
		player = GetParent().GetNode<Player>("Player");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (player != null)
		{
			Vector3 directionToPlayer = player.GlobalPosition - GlobalPosition;
			float distanceToPlayer = directionToPlayer.Length();

			if (distanceToPlayer <= DetectionRange)
			{
				directionToPlayer = directionToPlayer.Normalized();
				Velocity = directionToPlayer * Speed;
				MoveAndSlide();
			}
			else
			{
				Velocity = Vector3.Zero;
				MoveAndSlide();
			}
		}
	}
}
