using UnityEngine;

public abstract class WeaponData : ScriptableObject
{
	[Header("Weapon setting")]
	[Tooltip ("Название")]
	[SerializeField] private string _weaponName;
	[Tooltip ("Максимальное кол-во патронов")]
	[SerializeField] private int _maxAmmo;
	[Tooltip ("Урон одного выстрела (снаряда/пули)")]
	[SerializeField] private float _damage;
	[Tooltip ("Скорострельность (в выстрелах в секунду)")]
	[SerializeField] private float _rateOfFire;
	[Tooltip("Маска слоев")]
	[SerializeField] private LayerMask _layerMask;

	public string WeaponName => _weaponName;
	public int MaxAmmo => _maxAmmo;
	public float Damage => _damage;
	public float RateOfFire => _rateOfFire;
	public LayerMask LayerMask => _layerMask;
}
