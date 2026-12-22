/// Интерфейс читаемых объектов (книги, записки).
public interface IReadable : IInteractable
{
    /// Показывает UI-окно с текстом этого объекта.
    void ShowText();

    /// Закрывает UI-окно с текстом.
    void HideText();
}
