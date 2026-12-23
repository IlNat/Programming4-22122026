using Godot;

/// Компонент движения: двигает родительский узел к заданной цели.
/// Если родитель CharacterBody3D, движение идёт через MoveAndSlide() (так ходит Призрак),
/// иначе позиция меняется напрямую.
/// Скорость можно временно снижать через ApplySlow.
[GlobalClass]
public partial class MoveComponent : Node
{
    ///Скорость передвижения (единиц в секунду).
    [Export] public float Speed { get; set; } = 3.0f;

    /// На каком расстоянии от цели остановиться. 
    [Export] public float StopDistance { get; set; } = 0.1f;

    /// Точка, к которой движемся.
    public Vector3 Target { get; set; } = Vector3.Zero;

    /// Если false, компонент не двигает родителя.
    public bool IsMoving { get; set; } = true;

    /// Текущий множитель скорости (1 = обычная скорость).
    public float SpeedMultiplier { get; private set; } = 1.0f;

    private Node3D _body; // родитель, которого двигаем
    private CharacterBody3D _characterBody; // тот же родитель, если он CharacterBody3D
    private float _slowTimeLeft;

    public override void _Ready()
    {
        _body = GetParent<Node3D>();
        _characterBody = _body as CharacterBody3D;
    }

    /// Замедляет движение на время. Множитель 0 полностью останавливает цель.
    public void ApplySlow(float multiplier, float duration)
    {
        SpeedMultiplier = multiplier;
        _slowTimeLeft = duration;
    }

    public override void _PhysicsProcess(double delta)
    {
        UpdateSlow((float)delta);

        if (!IsMoving)
        {
            StopCharacter();
            return;
        }

        Vector3 direction = Target - _body.GlobalPosition;
        direction.Y = 0; // двигаемся только по горизонтали

        if (direction.Length() <= StopDistance)
        {
            StopCharacter();
            return;
        }

        Vector3 velocity = direction.Normalized() * Speed * SpeedMultiplier;

        if (_characterBody != null)
        {
            _characterBody.Velocity = velocity;
            _characterBody.MoveAndSlide();
        }
        else
        {
            _body.GlobalPosition += velocity * (float)delta;
        }
    }

    /// Останавливает CharacterBody3D, чтобы он не продолжал скользить по инерции.
    private void StopCharacter()
    {
        if (_characterBody != null)
        {
            _characterBody.Velocity = Vector3.Zero;
        }
    }

    /// Отсчитывает время замедления и возвращает нормальную скорость.
    private void UpdateSlow(float delta)
    {
        if (_slowTimeLeft <= 0)
        {
            return;
        }

        _slowTimeLeft -= delta;

        if (_slowTimeLeft <= 0)
        {
            SpeedMultiplier = 1.0f;
        }
    }
}
