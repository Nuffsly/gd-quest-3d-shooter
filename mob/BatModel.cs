using Godot;

namespace GdQuest_3dSurvivor.mob;

public partial class BatModel : Node3D
{
    private AnimationTree _animationTree;

    public override void _Ready()
    {
        _animationTree = GetNode<AnimationTree>("AnimationTree");
    }

    public void Hurt()
    {
        _animationTree.Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
    }
}