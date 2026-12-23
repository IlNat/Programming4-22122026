using Godot;

/// Взаимодействие игрока с миром: луч из камеры, подпись цели, нажатие E и атака.
/// Работает только с интерфейсами и ничего не знает о конкретных объектах.
public partial class PlayerInteractor : Node
{
    [Export] public int AttackDamage { get; set; } = 10;

    /// Сколько секунд держится временное сообщение (например, "Заперто").
    [Export] public float MessageDuration { get; set; } = 2.0f;

    private Player _player;
    private Inventory _inventory;
    private RayCast3D _rayCast;
    private Label _targetLabel;

    // Читаемый объект, текст которого сейчас открыт (null, если ничего не читаем).
    private IReadable _openedReader;

    // Временное сообщение по центру экрана.
    private string _message = "";
    private double _messageTimeLeft;

    public override void _Ready()
    {
        _player = GetParent<Player>();
        _inventory = _player.GetNode<Inventory>("Inventory");
        _rayCast = _player.GetNode<RayCast3D>("Camera3D/RayCast3D");
        _rayCast.AddException(_player); // луч не должен попадать в самого игрока
        _targetLabel = _player.GetNode<Label>("CanvasLayer/CameraLabel");
    }

    public override void _Process(double delta)
    {
        if (_messageTimeLeft > 0)
        {
            _messageTimeLeft -= delta;
        }

        UpdateTargetLabel();
    }

    public override void _Input(InputEvent @event)
    {
        if (_player.IsControlDisabled)
        {
            return;
        }

        if (@event.IsActionPressed("interact"))
        {
            HandleInteract();
        }

        if (@event.IsActionPressed("attack"))
        {
            HandleAttack();
        }
    }

    /// Возвращает объект, на который сейчас направлен луч (или null).
    private GodotObject GetTarget()
    {
        _rayCast.ForceRaycastUpdate();
        return _rayCast.GetCollider();
    }

    /// Показывает по центру экрана сообщение или название объекта, с которым можно взаимодействовать. 
    private void UpdateTargetLabel()
    {
        if (_player.IsControlDisabled)
        {
            _targetLabel.Text = "";
            return;
        }

        if (_messageTimeLeft > 0)
        {
            _targetLabel.Text = _message;
            return;
        }

        GodotObject target = GetTarget();

        bool canShow = _openedReader == null
                       && target is IInteractable
                       && target is Node;

        if (!canShow)
        {
            _targetLabel.Text = "";
            return;
        }

        string lockedSuffix = target is ILockable { IsLocked: true } ? " (заперто)" : "";
        _targetLabel.Text = $"Press 'E' to interact with {((Node)target).Name}{lockedSuffix}";
    }

    /// Нажатие E. Если открыт текст, закрываем его (и подбираем предмет, если он ещё и ICollectible).
    /// Если цель заперта, пробуем отпереть её ключом из инвентаря.
    /// Иначе взаимодействуем с объектом под лучом.
    private void HandleInteract()
    {
        if (_openedReader != null)
        {
            CloseReader();
            return;
        }

        if (GetTarget() is not IInteractable interactable)
        {
            return;
        }

        if (interactable is ILockable { IsLocked: true } lockable)
        {
            TryUnlock(lockable);
            return;
        }

        interactable.Interact();

        if (interactable is IReadable readable)
        {
            // Читаемый объект: запоминаем его и блокируем управление, пока текст открыт.
            _openedReader = readable;
            _player.IsReading = true;
        }
        else if (interactable is ICollectible collectible)
        {
            // Собираемый, но не читаемый (ключ, патроны): подбираем сразу.
            Collect(collectible);
        }
    }

    /// Проверяет, есть ли в инвентаре подходящий ключ, и отпирает объект.
    private void TryUnlock(ILockable lockable)
    {
        bool hasKey = _inventory.Has(lockable.RequiredKeyId);

        if (hasKey && lockable.TryUnlock(lockable.RequiredKeyId))
        {
            ShowMessage("Отперто. Нажмите E ещё раз.");
        }
        else
        {
            ShowMessage("Заперто. Нужен ключ.");
        }
    }

    /// Нажатие ЛКМ: наносим урон, если цель умеет его получать.
    private void HandleAttack()
    {
        if (_openedReader != null)
        {
            return;
        }

        if (GetTarget() is IDamageable damageable)
        {
            damageable.TakeDamage(AttackDamage);
        }
    }

    private void CloseReader()
    {
        _openedReader.HideText();
        _player.IsReading = false;

        // Читаемый объект может быть ещё и собираемым (записка): тогда подбираем его после закрытия текста.
        if (_openedReader is ICollectible collectible)
        {
            Collect(collectible);
        }

        _openedReader = null;
    }

    /// Кладёт предмет в инвентарь и сообщает предмету о подборе.
    private void Collect(ICollectible item)
    {
        _inventory.Add(item.ItemId, item.Amount);
        item.OnCollected();
    }

    private void ShowMessage(string text)
    {
        _message = text;
        _messageTimeLeft = MessageDuration;
    }
}
