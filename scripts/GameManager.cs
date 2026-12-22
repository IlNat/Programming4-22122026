using Godot;

/// Менеджер игры: следит за победой и поражением, выводит итоговое сообщение,
/// отключает управление игроком и закрывает игру по Esc.

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    [Export] public string WinMessage { get; set; } = "Победа! Все записки собраны";
    [Export] public string LoseMessage { get; set; } = "Поражение";

    /// Игра закончена (победа или поражение).
    public bool IsGameOver { get; private set; }

    private Player _player;
    private Inventory _inventory;
    private Label _endLabel;
    private int _totalNotes;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        _endLabel = GetNode<Label>("EndLayer/EndLabel");
        _endLabel.Visible = false;

        _totalNotes = GetTree().GetNodesInGroup("notes").Count;

        _player = GetTree().GetFirstNodeInGroup("player") as Player;
        _inventory = _player.GetNode<Inventory>("Inventory");
        _inventory.ItemChanged += OnItemChanged;
    }

    public override void _ExitTree()
    {
        if (_inventory != null)
        {
            _inventory.ItemChanged -= OnItemChanged;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }
    }

    /// Победа: собрана последняя записка.
    public void Win()
    {
        EndGame(WinMessage);
    }

    /// Поражение (например, Призрак догнал игрока).
    public void Lose()
    {
        EndGame(LoseMessage);
    }

    private void OnItemChanged(string itemId, int count)
    {
        if (itemId == "note" && _totalNotes > 0 && count >= _totalNotes)
        {
            Win();
        }
    }

    private void EndGame(string message)
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;
        _player.IsControlDisabled = true;

        _endLabel.Text = message;
        _endLabel.Visible = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }
}
