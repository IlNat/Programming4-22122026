using Godot;

/// Книга: при взаимодействии показывает окно со своим текстом.
/// У каждого экземпляра книги на сцене может быть свой текст (см. BookText в инспекторе).
public partial class Book : StaticBody3D, IReadable
{
	// Текст этой книги. Редактируется в инспекторе у каждого экземпляра отдельно.
	[Export(PropertyHint.MultilineText)]
	public string BookText { get; set; } = "Пустая книга.";

	// Сцена окна с текстом (ReadingWindow.tscn). Назначается один раз в Book.tscn.
	[Export] public PackedScene ReadingWindowScene { get; set; }

	private ReadingWindow _window;

	/// Взаимодействие с книгой = открыть её для чтения.
	public void Interact()
	{
		ShowText();
	}

	/// Создаёт окно с текстом и показывает его на экране.
	public void ShowText()
	{
		if (_window != null)
		{
			return;
		}

		_window = ReadingWindowScene.Instantiate<ReadingWindow>();
		_window.SetText(BookText);
		GetTree().CurrentScene.AddChild(_window);
	}

	/// Убирает окно с текстом.
	public void HideText()
	{
		_window?.QueueFree();
		_window = null;
	}
}
