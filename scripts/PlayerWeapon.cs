using Godot;

/// 
/// Пистолет игрока. Стреляет отдельным лучом (ShootRay), который бьёт дальше луча взаимодействия.
/// Патроны хранятся в инвентаре игрока под идентификатором AmmoItemId.
/// Урон наносится через IDamageable, поэтому попадание в Призрака замедляет его так же,
/// как обычная атака, а мебель и двери получают урон как от игрока.
/// 
public partial class PlayerWeapon : Node
{
    /// Идентификатор патронов в инвентаре (его используют и подбираемые патроны).
    public const string AmmoItemId = "ammo";

    /// Урон за один выстрел.
    [Export] public int ShotDamage { get; set; } = 25;

    ///Минимальное время между выстрелами (секунды).
    [Export] public float FireCooldown { get; set; } = 0.4f;

    /// Сколько патронов у игрока на старте.
    [Export] public int StartingAmmo { get; set; } = 6;

    private Player _player;
    private Inventory _inventory;
    private RayCast3D _shootRay;
    private double _cooldownLeft;

    public override void _Ready()
    {
        _player = GetParent<Player>();
        _inventory = _player.GetNode<Inventory>("Inventory");

        _shootRay = _player.GetNode<RayCast3D>("Camera3D/ShootRay");
        _shootRay.AddException(_player); // луч не должен попадать в самого игрока

        if (!InputMap.HasAction("shoot"))
        {
            GD.PushWarning("PlayerWeapon: в Input Map нет действия \"shoot\", стрельба отключена.");
            SetProcessInput(false);
        }

        // Стартовые патроны выдаём после того, как все ноды готовы (чтобы счётчик патронов их увидел). 
        CallDeferred(MethodName.GiveStartingAmmo);
    }

    public override void _Process(double delta)
    {
        if (_cooldownLeft > 0)
        {
            _cooldownLeft -= delta;
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (!@event.IsActionPressed("shoot"))
        {
            return;
        }

        // Во время чтения текста и после конца игры стрелять нельзя. 
        if (_player.IsReading || _player.IsControlDisabled)
        {
            return;
        }

        TryShoot();
    }

    /// Выдаёт стартовый запас патронов.
    public void GiveStartingAmmo()
    {
        if (StartingAmmo > 0)
        {
            _inventory.Add(AmmoItemId, StartingAmmo);
        }
    }

    /// Выстрел: тратит патрон и бьёт первый объект на пути луча, если он IDamageable.
    private void TryShoot()
    {
        if (_cooldownLeft > 0)
        {
            return;
        }

        // Патронов нет: выстрел блокируется.
        if (!_inventory.TryRemove(AmmoItemId))
        {
            return;
        }

        _cooldownLeft = FireCooldown;

        _shootRay.ForceRaycastUpdate();

        if (_shootRay.GetCollider() is IDamageable damageable)
        {
            damageable.TakeDamage(ShotDamage);
        }
    }
}
