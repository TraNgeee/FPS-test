using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileWeapon", menuName = "ScriptableObjects/ProjectileWeaponData")]
public class ProjectileWeaponData : WeaponData
{
	[Header("Projectile weapon")]
	[Tooltip("Префаб снаряда")]
	[SerializeField] private GameObject _projectilePrefab;
	[Tooltip("Время жизни снаряда")]
	[SerializeField] private float _projectileSpeed;
	[Tooltip("Размер взрыва")]
	[SerializeField] private float _explosionSize;
	[Tooltip("Время жизни снаряда")]
	[SerializeField] private float _projectileLivetime;

	public GameObject ProjectilePrefab => _projectilePrefab;
	public float ExplosionSize => _explosionSize;
	public float ProjectileSpeed => _projectileSpeed;
	public float ProjectileLivetime => _projectileLivetime;

}
