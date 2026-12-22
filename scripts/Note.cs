using Godot;

/// Записка: её можно прочитать (IReadable) и собрать (ICollectible).
/// Игрок читает записку по E, а после закрытия текста она автоматически попадает в инвентарь.
public partial class Note : StaticBody3D, ICollectible, IReadable
{
    // Текст этой записки. Редактируется в инспекторе у каждого экземпляра отдельно.
    [Export(PropertyHint.MultilineText)]
    public string NoteText { get; set; } = "Пустая записка.";

    // Сцена окна с текстом (ReadingWindow.tscn). Назначается один раз в Note.tscn.
    [Export] public PackedScene ReadingWindowScene { get; set; }

    /// Все записки делят один идентификатор, инвентарь их просто считает
    public string ItemId => "note";

    /// Одна записка = одна единица.
    public int Amount => 1;

    private ReadingWindow _window;

    public override void _EnterTree()
    {
        // По этой группе счётчик и менеджер игры узнают, сколько записок на уровне.
        AddToGroup("notes");
    }

    /// Взаимодействие с запиской = прочитать её. 
    public void Interact()
    {
        ShowText();
    }

    ///Создаёт окно с текстом записки и показывает его на экране.
    public void ShowText()
    {
        if (_window != null)
        {
            return;
        }

        _window = ReadingWindowScene.Instantiate<ReadingWindow>();
        _window.SetText(NoteText);
        GetTree().CurrentScene.AddChild(_window);
    }

    /// Убирает окно с текстом.
    public void HideText()
    {
        _window?.QueueFree();
        _window = null;
    }

    /// Игрок подобрал записку: прячем её со сцены и отключаем коллизию,
    /// чтобы луч игрока её больше не находил.
    public void OnCollected()
    {
        Visible = false;
        CollisionLayer = 0;
    }
}
