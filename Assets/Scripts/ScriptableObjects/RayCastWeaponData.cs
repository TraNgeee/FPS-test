using UnityEngine;

[CreateAssetMenu(fileName = "RayCastWeapon", menuName = "ScriptableObjects/RaycastWeaponData")]
public class RayCastWeaponData : WeaponData
{
	[Header("Raycast weapon")]
	[Tooltip("Дальность выстрела")]
	[SerializeField] private float _fireRange;
	[Tooltip("Кол-во снарядов/пуль выходящий за один выстрел")]
	[SerializeField] private int _shotCount;
	[Tooltip("Разброс оружия")]
	[SerializeField] private float _spreadFactor;

	public float FireRange => _fireRange;
	public int ShotCount => _shotCount;
	public float SpreadFactor => _spreadFactor;
}
