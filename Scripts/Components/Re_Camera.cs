using Godot;
using System;


public partial class Re_Camera : Camera3D
{
    [Export] private bool Follow_Player;
    [Export] private Player player;
[Export] private Area3D triggerArea;



public override void _Ready()
    {
       player = GetParent().GetNode<Player>("Player");
       triggerArea = GetNode<Area3D>("Trigger");
        triggerArea.BodyEntered += OnBodyEntered;
        triggerArea.BodyExited += OnBodyExited;
    }

    public void OnBodyEntered(Node3D body)
    {
        GD.Print("Player Detected");
        if (body is Player)
        {
        Current = true;
        Follow_Player = true;
        }
    }
    public void OnBodyExited(Node3D body)
    {
        GD.Print("Player Exited");
    }


public override void _PhysicsProcess(double delta)
    {
        if (Follow_Player && player != null)
        {
            LookAt(player.GlobalPosition);
        }
    
        
        
    }

}
