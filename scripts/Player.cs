using Godot;

/// Игрок. Сам по себе только хранит состояние (можно ли двигаться).
/// Вся логика вынесена в компоненты-потомки:
/// PlayerMovement (движение и обзор), PlayerInteractor (луч, E, атака), Inventory (предметы). 
[GlobalClass]
public partial class Player : CharacterBody3D
{
    /// true, пока открыта панель с текстом: перемещение заблокировано
    public bool IsReading { get; set; }

    ///true после победы или поражения: игрок больше ничем не управляет.
    public bool IsControlDisabled { get; set; }

    /// Можно ли сейчас перемещаться.
    public bool CanMove => !IsReading && !IsControlDisabled;

    /// Можно ли сейчас вертеть камерой. 
    public bool CanLook => !IsReading && !IsControlDisabled;

    public override void _EnterTree()
    {
        // Группа нужна, чтобы другие объекты (менеджер игры, Призрак) могли найти игрока.
        AddToGroup("player");
    }

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
}
