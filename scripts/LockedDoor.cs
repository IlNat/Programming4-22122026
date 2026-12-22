using Godot;

/// Запертая дверь: пока заперта, не открывается. После отпирания ключом
/// открывается и закрывается по E. Сломать её нельзя (иначе ключ был бы не нужен).
/// Скрипт висит на StaticBody3D "DoorHinge", как и у обычной двери Door.
public partial class LockedDoor : StaticBody3D, ILockable
{
    /// Идентификатор ключа, который отпирает эту дверь.
    [Export] public string RequiredKeyId { get; set; } = "door_key";

    /// Заперта ли дверь в начале игры
    [Export] public bool StartsLocked { get; set; } = true;

    /// Название анимации открывания в AnimationPlayer.
    [Export] public string OpenAnimationName { get; set; } = "Open";

    public bool IsLocked { get; private set; }

    private bool _isOpen;
    private AnimationPlayer _animationPlayer;

    public override void _Ready()
    {
        IsLocked = StartsLocked;

        // AnimationPlayer лежит рядом с петлёй (на уровне корня сцены).
        _animationPlayer = GetNode<AnimationPlayer>("../AnimationPlayer");
    }

    public bool TryUnlock(string keyId)
    {
        if (!IsLocked)
        {
            return true;
        }

        if (keyId != RequiredKeyId)
        {
            return false;
        }

        IsLocked = false;
        return true;
    }

    /// Открывает или закрывает дверь. Запертая дверь не реагирует.
    public void Interact()
    {
        if (IsLocked || _animationPlayer.IsPlaying())
        {
            return;
        }

        if (_isOpen)
        {
            _animationPlayer.PlayBackwards(OpenAnimationName);
        }
        else
        {
            _animationPlayer.Play(OpenAnimationName);
        }

        _isOpen = !_isOpen;
    }
}
