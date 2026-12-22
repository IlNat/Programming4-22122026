using Godot;

/// Движение игрока (WASD, гравитация) и обзор мышью.
/// Движение и обзор блокируются, пока игрок читает текст или игра закончена.
public partial class PlayerMovement : Node
{
    [Export] public float Speed { get; set; } = 5.0f;
    [Export] public float MouseSensitivity { get; set; } = 0.006f;
    [Export] public float MaxLookAngleDegrees { get; set; } = 85.0f;

    private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

    private Player _player;
    private Camera3D _camera;

    public override void _Ready()
    {
        _player = GetParent<Player>();
        _camera = _player.GetNode<Camera3D>("Camera3D");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = _player.Velocity;
        velocity.Y -= _gravity * (float)delta;

        Vector2 input = _player.CanMove
            ? Input.GetVector("left", "right", "forward", "backward")
            : Vector2.Zero;

        Vector3 movementDirection = _player.Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;

        _player.Velocity = velocity;
        _player.MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (!_player.CanLook)
        {
            return;
        }

        if (@event is InputEventMouseMotion mouseMotion)
        {
            Look(mouseMotion);
        }
    }

    /// Поворот игрока по горизонтали и камеры по вертикали.
    private void Look(InputEventMouseMotion mouseMotion)
    {
        _player.RotateY(-mouseMotion.Relative.X * MouseSensitivity);

        _camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
        Vector3 cameraRotation = _camera.Rotation;
        cameraRotation.X = Mathf.Clamp(
            cameraRotation.X,
            Mathf.DegToRad(-MaxLookAngleDegrees),
            Mathf.DegToRad(MaxLookAngleDegrees));
        _camera.Rotation = cameraRotation;
    }
}
