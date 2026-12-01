using UnityEngine;

public class ProjectileWeapon : Weapon
{
	private ProjectileWeaponData _projectileData => _data as ProjectileWeaponData;

	[SerializeField] private Transform _muzzlePoint;

	private void Awake()
	{
		if (_projectileData == null)
		{
			Debug.LogError("В оружие засунуты данные не от ProjectileWeaponData!");
			return;
		}
	}

	public override void Shoot()
	{
		if (_currentAmmo <= 0)
		{
			TryReload();
			return;
		}
		_currentAmmo--;

		Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

		GameObject bullet = Instantiate(_projectileData.ProjectilePrefab, _muzzlePoint.position, Quaternion.LookRotation(ray.direction));

		if (bullet.TryGetComponent(out Projectile projectile))
		{
			projectile.Setup(ray.direction, _projectileData);
		}
	}
}
