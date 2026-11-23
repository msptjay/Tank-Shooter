using Godot;
using System;

public partial class Enemy : CharacterBody3D
{
	public const float Speed = 5.0f;
	public float DetectionRange = 10.0f;
	public float AttackRange = 5.0f;
	public float AttackCooldown = 2.5f;
	public bool canAttack;
	public Player player;
	public MeshInstance3D EnemyHat;


	public override void _Ready()
	{
		player = GetParent().GetNode<Player>("Player");
		EnemyHat = GetNode<MeshInstance3D>("Hat");
	}

	public void EnemyAttack()
	{
		if (player != null)
		{
		player.GetNode<HealthComponent>("HealthComponent").TakeDamage(10);	
		}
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
			
			if (AttackCooldown > 0 )
			{
				canAttack = false;
				AttackCooldown -= (float)delta;
			}
			else
			{
				canAttack = true;
			}
			
			if (distanceToPlayer <= AttackRange && canAttack)
			{
		
				EnemyAttack();
				AttackCooldown = 5.0f;
			}
		}
	}
}
