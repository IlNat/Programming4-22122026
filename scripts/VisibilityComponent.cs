using System.Collections.Generic;
using Godot;

/// Компонент зоны видимости. Area3D находит объекты рядом, а для каждого найденного
/// объекта создаётся свой RayCast3D, который каждый тик направляется на цель.
/// Если первым на пути луча оказывается препятствие, цель скрыта.
/// Интересны только игрок (группа "player") и объекты с IDamageable.
/// Скрипт ожидает дочерний Area3D с названием "DetectionArea" у родителя.
[GlobalClass]
public partial class VisibilityComponent : Node
{
	/// Радиус зоны видимости (применяется к сфере в DetectionArea).
	[Export] public float Radius { get; set; } = 8.0f;

	/// Высота (от позиции владельца), из которой выпускаются лучи.
	[Export] public float EyeHeight { get; set; } = 1.0f;

	/// Высота над позицией цели, в которую целится луч.
	[Export] public float AimHeight { get; set; } = 0.7f;

	/// Слои физики, которые считаются препятствиями для линии обзора.
	[Export(PropertyHint.Layers3DPhysics)]
	public uint ObstacleMask { get; set; } = 1;

	/// Цели, которые в этот тик находятся в зоне и не закрыты препятствиями.
	public IReadOnlyList<Node3D> VisibleTargets => _visibleTargets;

	private readonly Dictionary<Node3D, RayCast3D> _rays = new();
	private readonly List<Node3D> _visibleTargets = new();

	private Node3D _owner3D;
	private Area3D _area;

	public override void _Ready()
	{
		_owner3D = GetParent<Node3D>();
		_area = _owner3D.GetNode<Area3D>("DetectionArea");

		// Радиус зоны задаётся в этом компоненте, чтобы он был в одном месте.
		CollisionShape3D shapeNode = _area.GetFirstChildOfType<CollisionShape3D>();
		if (shapeNode?.Shape is SphereShape3D sphere)
		{
			sphere.Radius = Radius;
		}
		else
		{
			GD.PushWarning("VisibilityComponent: в DetectionArea нужен CollisionShape3D с SphereShape3D.");
		}

		_area.BodyEntered += OnBodyEntered;
		_area.BodyExited += OnBodyExited;
	}

	public override void _ExitTree()
	{
		if (_area != null)
		{
			_area.BodyEntered -= OnBodyEntered;
			_area.BodyExited -= OnBodyExited;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		_visibleTargets.Clear();
		List<Node3D> invalidTargets = null;

		foreach (var (target, ray) in _rays)
		{
			// Цель могла быть уничтожена (например, сломанный стул).
			if (!IsInstanceValid(target) || target.IsQueuedForDeletion())
			{
				invalidTargets ??= new List<Node3D>();
				invalidTargets.Add(target);
				continue;
			}

			if (!ray.IsInsideTree())
			{
				continue;
			}

			// Луч меняет направление каждый тик: смотрит туда, где цель сейчас.
			Vector3 aimPoint = target.GlobalPosition + Vector3.Up * AimHeight;
			ray.TargetPosition = ray.ToLocal(aimPoint);
			ray.ForceRaycastUpdate();

			// Если первым на пути оказалось что-то кроме цели, цель скрыта.
			bool isBlocked = ray.IsColliding() && ray.GetCollider() != target;
			if (!isBlocked)
			{
				_visibleTargets.Add(target);
			}
		}

		if (invalidTargets != null)
		{
			foreach (Node3D target in invalidTargets)
			{
				RemoveTarget(target);
			}
		}
	}

	/// Объект вошёл в зону: если он интересен, создаём для него луч.
	private void OnBodyEntered(Node3D body)
	{
		if (body == _owner3D || _rays.ContainsKey(body))
		{
			return;
		}

		if (!body.IsInGroup("player") && body is not IDamageable)
		{
			return;
		}

		RayCast3D ray = new RayCast3D
		{
			CollisionMask = ObstacleMask,
			Position = Vector3.Up * EyeHeight
		};

		_owner3D.AddChild(ray);
		_rays[body] = ray;
	}

	private void OnBodyExited(Node3D body)
	{
		RemoveTarget(body);
	}

	/// Удаляет цель вместе с её лучом.
	private void RemoveTarget(Node3D target)
	{
		if (_rays.Remove(target, out RayCast3D ray) && IsInstanceValid(ray))
		{
			ray.QueueFree();
		}

		_visibleTargets.Remove(target);
	}
}
