using UnityEngine;

public class Shoot : MonoBehaviour
{
    public float range = 2000f;
    public CameraSwitcher camSwitcher;

    public GameObject bulletPrefab;
    public Transform firePoint1;
    public Transform firePoint2;
    public float bulletSpeed = 200f;

    public AudioSource shootAudio;
    public AudioClip shootClip;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            shootAudio.PlayOneShot(shootClip);
            ShootRay();
        }
    }

    void ShootRay()
    {
        Camera cam = camSwitcher.GetCurrentCamera();

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        RaycastHit hit;

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit, range))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.origin + ray.direction * range;
        }

        // Bắn từ cả 2 điểm tới cùng 1 target
        SpawnBullet(firePoint1, targetPoint);
        SpawnBullet(firePoint2, targetPoint);
    }

    void SpawnBullet(Transform firePoint, Vector3 target)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Vector3 dir = (target - firePoint.position).normalized;

        bullet.transform.forward = dir;

        Bullet b = bullet.GetComponent<Bullet>();
        b.speed = bulletSpeed;

        Destroy(bullet, 8f);
    }
}