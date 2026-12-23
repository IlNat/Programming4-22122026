using System.Collections.Generic;
using Godot;

/// Призрак: ходит сквозь стены, виден всегда, не умирает (урон лишь замедляет его).
/// Поведение:
///  1. Видит игрока: преследует его, при контакте игра проиграна.
///  2. Игрока не видит, но видит IDamageable предмет: идёт к нему и бьёт.
///  3. Никого не видит: ожидает и ходит между случайными точками (маркерами).
/// Движение делает MoveComponent, обнаружение и линию обзора VisibilityComponent.
public partial class GhostEnemy : CharacterBody3D, IDamageable
{
	/// Множитель скорости при попадании (0.3 = 30% от обычной скорости). 
	[Export] public float SlowMultiplier { get; set; } = 0.3f;

	/// Сколько секунд длится замедление.
	[Export] public float SlowDuration { get; set; } = 2.0f;

	/// На каком расстоянии Призрак бьёт предмет или касается игрока
	[Export] public float AttackRange { get; set; } = 1.2f;

	/// Урон по предметам за один удар.
	[Export] public int AttackDamage { get; set; } = 10;

	/// Секунд между ударами по предметам.
	[Export] public float AttackCooldown { get; set; } = 1.0f;

	/// Сколько секунд Призрак ждёт, добравшись до очередной точки.
	[Export] public float WanderPauseDuration { get; set; } = 1.5f;

	/// На каком расстоянии точка патруля считается достигнутой.
	[Export] public float PointReachedDistance { get; set; } = 0.5f;

	/// Маркеры, между которыми Призрак ходит, пока никого не видит.
	[Export] public Godot.Collections.Array<Marker3D> PatrolPoints { get; set; } = new();

	private enum GhostState
	{
		Wandering,
		ChasingPlayer,
		AttackingObject
	}

	private GhostState _state = GhostState.Wandering;
	private MoveComponent _moveComponent;
	private VisibilityComponent _visibilityComponent;
	private MeshInstance3D _mesh;
	private StandardMaterial3D _material;

	private Marker3D _currentPoint;
	private double _pauseTimeLeft;
	private double _attackCooldownLeft;

	public override void _Ready()
	{
		_moveComponent = GetNode<MoveComponent>("MoveComponent");
		_visibilityComponent = GetNode<VisibilityComponent>("VisibilityComponent");

		// Меш ищем по типу, чтобы не зависеть от названия ноды.
		_mesh = this.GetFirstChildOfType<MeshInstance3D>();
		_material = _mesh?.MaterialOverride as StandardMaterial3D;

		if (_material == null)
		{
			GD.PushWarning("GhostEnemy: у меша не задан Material Override (StandardMaterial3D), " +
						   "Призрак не будет виден сквозь стены.");
		}

		// На старте Призрак постоянно виден.
		SetAlwaysVisible();

		foreach (Marker3D point in PatrolPoints)
		{
			if (point == null)
			{
				GD.PushWarning("GhostEnemy: в Patrol Points есть пустой слот (маркер не назначен).");
				break;
			}
		}

		PickRandomPatrolPoint();
	}

	/// Призрак виден сквозь стены (отключаем проверку глубины у материала).
	public void SetAlwaysVisible()
	{
		if (_material != null)
		{
			_material.NoDepthTest = true;
		}
	}

	/// Призрак скрывается за геометрией, как обычный объект (проверка глубины включена).
	public void SetHidden()
	{
		if (_material != null)
		{
			_material.NoDepthTest = false;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		// После победы или поражения Призрак останавливается.
		if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
		{
			_moveComponent.IsMoving = false;
			return;
		}

		_attackCooldownLeft -= delta;

		FindTargets(out Node3D player, out Node3D nearestObject);

		if (player != null)
		{
			ChasePlayer(player);
		}
		else if (nearestObject != null)
		{
			AttackObject(nearestObject);
		}
		else
		{
			Wander(delta);
		}
	}

	/// Урон Призрака не убивает, а временно замедляет.
	public void TakeDamage(int amount)
	{
		_moveComponent.ApplySlow(SlowMultiplier, SlowDuration);
	}

	/// Призрак бессмертен, поэтому смерти нет.
	public void Die()
	{
	}

	/// Взаимодействие с Призраком ничего не делает (метод нужен из-за IDamageable).
	public void Interact()
	{
	}

	/// Из видимых целей выбирает игрока и ближайший разрушаемый предмет.
	private void FindTargets(out Node3D player, out Node3D nearestObject)
	{
		player = null;
		nearestObject = null;
		float nearestDistance = float.MaxValue;

		foreach (Node3D target in _visibilityComponent.VisibleTargets)
		{
			if (target.IsInGroup("player"))
			{
				player = target;
			}
			else if (target is IDamageable)
			{
				float distance = HorizontalDistanceTo(target);
				if (distance < nearestDistance)
				{
					nearestDistance = distance;
					nearestObject = target;
				}
			}
		}
	}

	private void ChasePlayer(Node3D player)
	{
		SetState(GhostState.ChasingPlayer);

		_moveComponent.IsMoving = true;
		_moveComponent.Target = player.GlobalPosition;

		// Контакт с игроком: поражение.
		if (HorizontalDistanceTo(player) <= AttackRange)
		{
			GameManager.Instance?.Lose();
		}
	}

	private void AttackObject(Node3D target)
	{
		SetState(GhostState.AttackingObject);

		_moveComponent.IsMoving = true;
		_moveComponent.Target = target.GlobalPosition;

		// Бьём предмет через интерфейс, точно так же, как это делает игрок.
		if (HorizontalDistanceTo(target) <= AttackRange
			&& _attackCooldownLeft <= 0
			&& target is IDamageable damageable)
		{
			damageable.TakeDamage(AttackDamage);
			_attackCooldownLeft = AttackCooldown;
		}
	}

	/// Ожидание: идёт к случайной точке, постояв, выбирает следующую.
	private void Wander(double delta)
	{
		SetState(GhostState.Wandering);

		if (_currentPoint == null)
		{
			PickRandomPatrolPoint();
		}

		if (_currentPoint == null)
		{
			// Точек патруля нет вообще: просто стоим.
			_moveComponent.IsMoving = false;
			return;
		}

		// Стоим на точке и ждём.
		if (_pauseTimeLeft > 0)
		{
			_moveComponent.IsMoving = false;
			_pauseTimeLeft -= delta;

			if (_pauseTimeLeft <= 0)
			{
				PickRandomPatrolPoint();
			}

			return;
		}

		// MoveComponent останавливается на StopDistance от цели, поэтому точка должна считаться
		// достигнутой не ближе этого расстояния (иначе Призрак встанет и никогда её не "достигнет")
		float reachDistance = Mathf.Max(PointReachedDistance, _moveComponent.StopDistance + 0.1f);

		if (HorizontalDistanceTo(_currentPoint) <= reachDistance)
		{
			_pauseTimeLeft = WanderPauseDuration;
			_moveComponent.IsMoving = false;
			return;
		}

		_moveComponent.IsMoving = true;
		_moveComponent.Target = _currentPoint.GlobalPosition;
	}

	/// Случайно выбирает одну из точек патруля (стараясь не повторять текущую).
	private void PickRandomPatrolPoint()
	{
		// Пустые слоты массива (маркер не назначен) пропускаем.
		List<Marker3D> validPoints = new();
		foreach (Marker3D point in PatrolPoints)
		{
			if (point != null && IsInstanceValid(point))
			{
				validPoints.Add(point);
			}
		}

		if (validPoints.Count == 0)
		{
			_currentPoint = null;
			return;
		}

		if (validPoints.Count > 1 && _currentPoint != null)
		{
			validPoints.Remove(_currentPoint);
		}

		_currentPoint = validPoints[(int)(GD.Randi() % (uint)validPoints.Count)];
	}

	private void SetState(GhostState newState)
	{
		if (_state == newState)
		{
			return;
		}

		_state = newState;
		GD.Print($"Призрак: {_state}");
	}

	/// Расстояние до объекта по горизонтали (высоту не учитываем).
	private float HorizontalDistanceTo(Node3D other)
	{
		Vector3 offset = other.GlobalPosition - GlobalPosition;
		offset.Y = 0;
		return offset.Length();
	}
}
