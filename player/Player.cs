using Godot;

namespace GdQuest_3dSurvivor.player;

public partial class Player : CharacterBody3D
{
    private const float HorizontalMouseScale = 0.1f;
    private const float VerticalMouseScale = 0.1f;
    private const float MoveSpeed = 5.5f;
    private const float DashBoost = 15f;
    private const float CoyoteTime = 0.5f;
    private const int Jumps = 1;
    private const int Dashes = 1;
    
    private float _currentCoyoteTime = 0;
    private int _currentJumps = 0;
    private int _currentDashes = 0;
    private Camera3D _camera;
    
    private PackedScene _bulletScene = ResourceLoader.Load<PackedScene>("res://player/bullet_3d.tscn");
    private Node3D _bulletMarker;
    private Timer _bulletTimer;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Camera3D");
        Input.SetMouseMode(Input.MouseModeEnum.Captured);
        _bulletMarker = GetNode<Node3D>("Camera3D/Marker3D");
        _bulletTimer = GetNode<Timer>("BulletTimer");
    }
    
    public override void _UnhandledInput(InputEvent unhandledEvent)
    {
        if (unhandledEvent is InputEventMouseMotion mouseMoveEvent)
        {
            // Add Rotation
            RotateY(Mathf.DegToRad(-mouseMoveEvent.Relative.X * HorizontalMouseScale));

            var newX = Mathf.Clamp(_camera.RotationDegrees.X - mouseMoveEvent.Relative.Y * VerticalMouseScale, -80, 90);
            _camera.RotationDegrees = new Vector3(newX, _camera.RotationDegrees.Y, _camera.RotationDegrees.Z);
        }
        else if (unhandledEvent.IsActionPressed("ui_cancel"))
        {
            Input.SetMouseMode(Input.MouseModeEnum.Visible);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var inputDirection2D = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var inputDirection3D = new Vector3(inputDirection2D.X, 0, inputDirection2D.Y);
        var direction = Transform.Basis * inputDirection3D;
        var moveSpeed = 0f;
        
        // Gravity
        var verticalVelocity = Velocity.Y - 20 * (float)delta;
        
        // Coyote timer
        if (IsOnFloor())
        {
            _currentCoyoteTime = 0;
            _currentJumps = 0;
        }
        else
        {
            _currentCoyoteTime += (float)delta;
        }
        
        // Jumping
        if (Input.IsActionJustPressed("jump") && _currentJumps < Jumps && _currentCoyoteTime < CoyoteTime)
        {
            _currentJumps++;
            verticalVelocity = 10;
        }
        else if (Input.IsActionJustReleased("jump") && Velocity.Y > 0)
        {
            verticalVelocity /= 2;
        }

        var horizontalVelocity = new Vector2(Velocity.X, Velocity.Z).Length();
        // Dashing
        moveSpeed = horizontalVelocity - 50 * (float)delta;
        if (Input.IsActionJustPressed("dash"))
        {
            _currentDashes++;
            moveSpeed = MoveSpeed + DashBoost;
        }
        else
        {
            moveSpeed = Mathf.Max(MoveSpeed, moveSpeed);
        }
        
        // Set Velocity, no more movement input after this!
        Velocity = new Vector3(direction.X * moveSpeed, verticalVelocity, direction.Z * moveSpeed);
        MoveAndSlide();

        // Shooting
        if (Input.IsActionPressed("shoot") && _bulletTimer.IsStopped())
        {
            ShootBullet();
        }
    }

    private void ShootBullet()
    {
        var bullet = _bulletScene.Instantiate<Bullet3D>();
        _bulletMarker.AddChild(bullet);
        bullet.SetGlobalTransform(_bulletMarker.GlobalTransform);

        _bulletTimer.Start();
    }
}