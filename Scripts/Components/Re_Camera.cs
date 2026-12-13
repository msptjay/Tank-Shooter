using Godot;
using System;


public partial class Re_Camera : Camera3D
{
    [Export] private bool Follow_Player;
    [Export] private Player player;


public override void _Ready()
    {
        player = GetParent().GetNode<Player>("Player");
       
    }

    public void OnBodyEntered(Node3D body)
    {
        if (body is Player)
        {
           Current = true;
        }
    }


public override void _PhysicsProcess(double delta)
    {
        if (Follow_Player && player != null)
        {
            LookAt(player.GlobalPosition);
        }
        
    }

}
