using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    public Transform launchpoint;
    public GameObject projectilePrefab;

    private bool canFire = true; // Tracks whether the launcher can fire

    public void FireProjectile()
    {
        if (canFire)
        {
            // Instantiate the projectile
            GameObject projectile = Instantiate(projectilePrefab, launchpoint.position, projectilePrefab.transform.rotation);
            Vector3 origScale = projectile.transform.localScale;
            projectile.transform.localScale = new Vector3(
                origScale.x * transform.localScale.x > 0 ? 1 : -1,
                origScale.y,
                origScale.z
            );

            // Start the cooldown
            StartCoroutine(Cooldown());
        }
    }

    private IEnumerator Cooldown()
    {
        canFire = false; // Disable firing
        yield return new WaitForSeconds(3); // Wait for 3 seconds
        canFire = true; // Re-enable firing
    }
}
