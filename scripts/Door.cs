using Godot;

/// Дверь: открывается и закрывается по E, получает урон от игрока.
/// Скрипт висит на StaticBody3D "DoorHinge" (петля с полотном двери),
/// поэтому луч игрока попадает именно в этот узел.
public partial class Door : StaticBody3D, IDamageable
{
	[Export] public int MaxHealth { get; set; } = 50;

	// Название анимации открывания в AnimationPlayer.
	[Export] public string OpenAnimationName { get; set; } = "Open";

	private int _health;
	private bool _isOpen;
	private AnimationPlayer _animationPlayer;

	public override void _Ready()
	{
		_health = MaxHealth;

		// AnimationPlayer лежит рядом с петлёй двери(на уровне корня сцены Door).
		_animationPlayer = GetNode<AnimationPlayer>("../AnimationPlayer");
	}

	/// Открывает дверь, а если она уже открыта — проигрывает анимацию в обратную сторону.
	public void Interact()
	{
		// Пока дверь двигается, повторные нажатия игнорируем.
		if (_animationPlayer.IsPlaying())
		{
			return;
		}

		if (_isOpen)
		{
			_animationPlayer.PlayBackwards(OpenAnimationName);
		}
		else
		{
			_animationPlayer.Play(OpenAnimationName);
		}

		_isOpen = !_isOpen;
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

	/// Выбитая дверь исчезает: остаётся только рама.
	public void Die()
	{
		QueueFree();
	}
}
