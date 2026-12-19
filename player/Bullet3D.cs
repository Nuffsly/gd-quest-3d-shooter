using GdQuest_3dSurvivor.mob;
using Godot;

namespace GdQuest_3dSurvivor.player;

public partial class Bullet3D : Area3D
{
    private const float BulletSpeed = 30;
    private const float Range = 40;

    private float _travelledDistance = 0;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += -Transform.Basis.Z * BulletSpeed * (float)delta;
        _travelledDistance += BulletSpeed * (float)delta;

        if (_travelledDistance > Range)
        {
            QueueFree();
        }
    }

    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
    }

    private void OnBodyEntered(Node body)
    {
        switch (body)
        {
            case Player:
                return;
            case Mob mob:
                mob.TakeDamage();
                break;
        }

        QueueFree();
    }
}
