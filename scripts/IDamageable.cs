/// Интерфейс разрушаемых объектов (дверь, стул).
public interface IDamageable : IInteractable
{
    /// Нанести объекту урон. Если здоровье закончилось, объект должен вызвать Die().
    void TakeDamage(int amount);

    /// Уничтожение объекта.
    void Die();
}
