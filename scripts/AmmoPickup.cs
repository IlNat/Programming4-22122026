using Godot;

/// Патроны: собираемый предмет (только ICollectible). Подбор пополняет запас патронов в инвентаре. 
public partial class AmmoPickup : StaticBody3D, ICollectible
{
    /// Сколько патронов в пачке.
    [Export] public int AmmoAmount { get; set; } = 6;

    public string ItemId => PlayerWeapon.AmmoItemId;

    public int Amount => AmmoAmount;

    /// Сами патроны при взаимодействии ничего не делают: подбор выполняет игрок.
    public void Interact()
    {
    }

    /// Патроны перешли в инвентарь, поэтому пачка исчезает со сцены. 
    public void OnCollected()
    {
        QueueFree();
    }
}
