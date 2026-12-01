using UnityEngine;

public class RaycastWeapon : Weapon
{
	private  RayCastWeaponData _raycastData => _data as RayCastWeaponData;

	private void Awake()
	{
		if (_raycastData == null)
		{
			Debug.LogError("В оружие засунуты данные не от RaycastWeaponData!");
			return;
		}
	}
	private void PerformAttack()
	{
		Transform camTransform = Camera.main.transform;

		Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

		Vector2 spread = Random.insideUnitCircle * _raycastData.SpreadFactor;
		Vector3 direction = ray.direction
				  + camTransform.right * spread.x
				  + camTransform.up * spread.y;

		ray = new Ray(ray.origin, direction.normalized);

		if (Physics.Raycast(ray, out RaycastHit hit, _raycastData.FireRange, _raycastData.LayerMask))
		{
			var hitCollider = hit.collider;

			if (hitCollider.TryGetComponent(out IDamageable damageable))
			{
				damageable.TakeDamage(_raycastData.Damage);
			}
		}
	}

	public override void Shoot()
	{
		if (_currentAmmo > 0)
		{
			_currentAmmo--;
			for (int i = 0; i < _raycastData.ShotCount; i++)
			{
				PerformAttack();
			}
		}
		else
		TryReload();
	}
}
