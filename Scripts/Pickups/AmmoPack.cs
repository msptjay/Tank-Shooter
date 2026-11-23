using Godot;
using System;

public partial class AmmoPack: Area3D
{
	public bool monitoring = true;
	public PickupManager pickup;
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is Player player)
		{
			pickup = player.GetNode<PickupManager>("PickupManager");
			pickup.Pickup(this);
			GD.Print("Picked up pickup!");
			QueueFree();
		}
		
	}

	
}
