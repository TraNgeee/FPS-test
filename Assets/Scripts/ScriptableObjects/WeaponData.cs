using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "ScriptableObjects/WeaponDate")]
public class WeaponData : ScriptableObject
{
	[Header("Weapon setting")]
	[Tooltip ("Название")]
	[SerializeField] private string _weaponName;
	[Tooltip ("Максимальное кол-во патронов")]
	[SerializeField] private int _maxAmmo;
	[Tooltip ("Урон одного выстрела (снаряда/пули)")]
	[SerializeField] private float _damage;
	[Tooltip ("Дальность выстрела")]
	[SerializeField] private float _fireRange;
	[Tooltip ("Кол-во снарядов/пуль выходящий за один выстрел")]
	[SerializeField] private int _shotCount;
	[Tooltip ("Скорострельность (в выстрелах в секунду)")]
	[SerializeField] private float _rateOfFire;
	[Tooltip("Разброс оружия")]
	[SerializeField] private float _spreadFactor;
	[Tooltip("Маска слоев")]
	[SerializeField] private LayerMask _layerMask;

	[Header ("Projectile weapon")]
	[Tooltip ("Это projectile оружие?")]
	[SerializeField] private bool _isProjectile;
	[SerializeField] private GameObject _projectilePrefab;
	[SerializeField] private float _explosionSize;

	public string WeaponName => _weaponName;
	public int MaxAmmo => _maxAmmo;
	public float Damage => _damage;
	public float FireRange => _fireRange;
	public int ShotCount => _shotCount;
	public float RateOfFire => _rateOfFire;
	public float SpreadFactor => _spreadFactor;
	public LayerMask LayerMask => _layerMask;

	public bool IsProjectile => _isProjectile;
	public GameObject ProjectilePrefab => _projectilePrefab;
	public float ExplosionSize => _explosionSize;
}
