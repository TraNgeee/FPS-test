using UnityEngine;
using UnityEngine.Pool;

public class ProjectileWeapon : Weapon
{
	private ProjectileWeaponData _projectileData => _data as ProjectileWeaponData;
	private ObjectPool<Projectile> _projectilePool;

	[SerializeField] private Transform _muzzlePoint;

	private void Awake()
	{
		if (_projectileData == null)
		{
			Debug.LogError("В оружие засунуты данные не от ProjectileWeaponData!");
			return;
		}
		if (_projectileData.ProjectilePrefab == null)
		{
			Debug.LogError("На оружии не весит префаб снаряда");
		}

		_projectilePool = new ObjectPool<Projectile>(
			createFunc: () =>
			{
				var projectile = Instantiate(_projectileData.ProjectilePrefab.GetComponent<Projectile>());
				projectile.OnExploded += ReturnBullet;
				return projectile;
			},
			actionOnGet: (obj) => obj.gameObject.SetActive(true),
			actionOnRelease: (obj) => obj.gameObject.SetActive(false),
			actionOnDestroy: (obj) =>
			{
			if (obj != null) obj.OnExploded -= ReturnBullet;
				Destroy(obj.gameObject);
			},
			collectionCheck: true,
			defaultCapacity: 10,
			maxSize: 32
		);
	}

	private void ReturnBullet(Projectile bullet)
	{
		bullet.Shutdown();
		_projectilePool.Release(bullet);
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

		Projectile bullet = _projectilePool.Get();

		bullet.transform.SetPositionAndRotation(
			_muzzlePoint.position,
			Quaternion.LookRotation(ray.direction)
		);
		
		bullet.Setup(ray.direction, _projectileData);
	}
}
