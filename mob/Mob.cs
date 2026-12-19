using Godot;

namespace GdQuest_3dSurvivor.mob;

public partial class Mob : RigidBody3D
{
    private BatModel _batModel;

    public override void _Ready()
    {
        _batModel = GetNode<BatModel>("bat_model");
    }

    public void TakeDamage()
    {
        _batModel.Hurt();
    }
}