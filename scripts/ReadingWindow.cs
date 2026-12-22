using Godot;

/// Окно с текстом для чтения(UI). Используется книгами и запиской:
/// объект создаёт экземпляр этой сцены, задаёт текст и добавляет окно на экран.
public partial class ReadingWindow : CanvasLayer
{
    /// Устанавливает отображаемый текст.
    public void SetText(string text)
    {
        GetNode<Label>("PanelContainer/VBoxContainer/TextLabel").Text = text;
    }
}
