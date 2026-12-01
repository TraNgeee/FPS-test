using UnityEngine;

public class TestEnemy : MonoBehaviour, IDamageable
{
	public void TakeDamage(float damage)
	{
		Debug.Log($"Ай в меня попали. Нанесенный урон {damage}. Я {gameObject.name}");
	}
}
