using Godot;

/// Запертый дневник: пока заперт, его нельзя прочитать. После отпирания ключом
/// взаимодействие открывает окно с текстом (как у книги).
public partial class LockedDiary : StaticBody3D, ILockable, IReadable
{
    /// Идентификатор ключа, который отпирает этот дневник.
    [Export] public string RequiredKeyId { get; set; } = "diary_key";

    /// Заперт ли дневник в начале игры.
    [Export] public bool StartsLocked { get; set; } = true;

    // Текст дневника. Редактируется в инспекторе.
    [Export(PropertyHint.MultilineText)]
    public string DiaryText { get; set; } = "Пустой дневник.";

    // Сцена окна с текстом (ReadingWindow.tscn). Назначается один раз в LockedDiary.tscn.
    [Export] public PackedScene ReadingWindowScene { get; set; }

    public bool IsLocked { get; private set; }

    private ReadingWindow _window;

    public override void _Ready()
    {
        IsLocked = StartsLocked;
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

    /// Читает дневник. Запертый дневник не реагирует.
    public void Interact()
    {
        if (IsLocked)
        {
            return;
        }

        ShowText();
    }

    public void ShowText()
    {
        if (_window != null)
        {
            return;
        }

        _window = ReadingWindowScene.Instantiate<ReadingWindow>();
        _window.SetText(DiaryText);
        GetTree().CurrentScene.AddChild(_window);
    }

    public void HideText()
    {
        _window?.QueueFree();
        _window = null;
    }
}
