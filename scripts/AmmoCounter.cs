using Godot;

/// Индикатор патронов на экране. Когда патроны закончились, текст краснеет.
public partial class AmmoCounter : Label
{
    private Inventory _inventory;

    public override void _Ready()
    {
        // Label лежит в CanvasLayer, а тот в Player: Player/Inventory.
        _inventory = GetNode<Inventory>("../../Inventory");
        _inventory.ItemChanged += OnItemChanged;

        UpdateText(_inventory.GetCount(PlayerWeapon.AmmoItemId));
    }

    public override void _ExitTree()
    {
        if (_inventory != null)
        {
            _inventory.ItemChanged -= OnItemChanged;
        }
    }

    private void OnItemChanged(string itemId, int count)
    {
        if (itemId == PlayerWeapon.AmmoItemId)
        {
            UpdateText(count);
        }
    }

    private void UpdateText(int ammo)
    {
        Text = $"Патроны: {ammo}";
        Modulate = ammo == 0 ? Colors.Red : Colors.White;
    }
}
