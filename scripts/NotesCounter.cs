using Godot;

/// Счётчик записок на экране в формате "1/8".
/// Всего записок считается по группе "notes" (в неё записка входит сама).
public partial class NotesCounter : Label
{
    private Inventory _inventory;
    private int _totalNotes;

    public override void _Ready()
    {
        _totalNotes = GetTree().GetNodesInGroup("notes").Count;

        // Label лежит в CanvasLayer, а тот в Player: Player/Inventory.
        _inventory = GetNode<Inventory>("../../Inventory");
        _inventory.ItemChanged += OnItemChanged;

        UpdateText(0);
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
        if (itemId == "note")
        {
            UpdateText(count);
        }
    }

    private void UpdateText(int collected)
    {
        Text = $"{collected}/{_totalNotes}";
    }
}
