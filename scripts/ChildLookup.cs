using Godot;

/// Вспомогательный метод: находит первую дочернюю ноду нужного типа, независимо от её названия.
public static class ChildLookup
{
    /// Возвращает первую вложенную ноду типа T или null, если такой нет.
    public static T GetFirstChildOfType<T>(this Node parent) where T : Node
    {
        Godot.Collections.Array<Node> found = parent.FindChildren("*", typeof(T).Name, true, false);
        return found.Count > 0 ? found[0] as T : null;
    }
}
