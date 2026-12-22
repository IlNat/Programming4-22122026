using Godot;

/// Ключ: собираемый предмет. Игрок подбирает его по E, ключ попадает в инвентарь
/// и исчезает со сцены. Какой замок он открывает, определяет KeyId.
public partial class KeyItem : StaticBody3D, ICollectible
{
	/// Идентификатор ключа. Должен совпадать с RequiredKeyId запертого объекта.
	[Export] public string KeyId { get; set; } = "door_key";

	public string ItemId => KeyId;

	public int Amount => 1;

	/// Сам ключ при взаимодействии ничего не делает: подбор выполняет игрок.
	public void Interact()
	{
	}

	/// Ключ лежит в инвентаре, поэтому со сцены он убирается. 
	public void OnCollected()
	{
		QueueFree();
	}
}
