using UnityEngine;

public class RaycastWeapon : Weapon
{
	public override void Shoot()
	{
		if (_currentAmmo > 0)
		{
			_currentAmmo--;
			for (int i = 0; i < _data.ShotCount; i++)
			{
				PerformAttack();
			}
		}
		else
		TryReload();
	}
	private void PerformAttack()
	{
		Transform camTransform = Camera.main.transform;

		Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

		Vector2 spread = Random.insideUnitCircle * _data.SpreadFactor;
		Vector3 direction = ray.direction
				  + camTransform.right * spread.x
				  + camTransform.up * spread.y;

		ray = new Ray(ray.origin, direction.normalized);

		if (Physics.Raycast(ray, out RaycastHit hit, _data.FireRange, _data.LayerMask))
		{
			var hitCollider = hit.collider;

			if (hitCollider.TryGetComponent(out IDamageable damageable))
			{
				damageable.TakeDamage(_data.Damage);
			}
		}
	}
}
