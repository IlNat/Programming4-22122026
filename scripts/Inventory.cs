using System;
using System.Collections.Generic;
using Godot;

/// Инвентарь игрока: хранит количество собранных предметов по их идентификаторам.
/// Ничего не знает о типах предметов, только об ItemId и количестве.
public partial class Inventory : Node
{
    private readonly Dictionary<string, int> _items = new();

    /// Вызывается при любом изменении: идентификатор предмета и его новое количество.
    public event Action<string, int> ItemChanged;

    /// Добавляет предмет в инвентарь.
    public void Add(string itemId, int amount)
    {
        _items[itemId] = GetCount(itemId) + amount;
        ItemChanged?.Invoke(itemId, _items[itemId]);
    }

    /// Есть ли хотя бы одна единица предмета
    public bool Has(string itemId)
    {
        return GetCount(itemId) > 0;
    }

    /// Сколько единиц предмета лежит в инвентаре.
    public int GetCount(string itemId)
    {
        return _items.TryGetValue(itemId, out int count) ? count : 0;
    }

    /// Убирает предмет из инвентаря. Возвращает false, если предмета не хватает.
    public bool TryRemove(string itemId, int amount = 1)
    {
        if (GetCount(itemId) < amount)
        {
            return false;
        }

        _items[itemId] -= amount;
        ItemChanged?.Invoke(itemId, _items[itemId]);
        return true;
    }
}
