using Godot;

/// Стул: ничего не делает при взаимодействии, но может быть сломан.
public partial class Chair : StaticBody3D, IDamageable
{
    [Export] public int MaxHealth { get; set; } = 10;

    private int _health;

    public override void _Ready()
    {
        _health = MaxHealth;
    }

    /// У стула взаимодействие ничего не делает (но игрок всё равно видит его название).
    public void Interact()
    {
    }

    public void TakeDamage(int amount)
    {
        _health -= amount;
        GD.Print($"{Name}: осталось здоровья {_health}");

        if (_health <= 0)
        {
            Die();
        }
    }

    /// Сломанный стул исчезает со сцены.
    public void Die()
    {
        QueueFree();
    }
}
