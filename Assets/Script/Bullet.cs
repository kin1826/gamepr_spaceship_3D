using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 200f;
    public float damage = 25f;

    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        Vector3 move = transform.forward * speed * Time.deltaTime;

        Ray ray = new Ray(lastPosition, move.normalized);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, move.magnitude))
        {
            Health h = hit.collider.GetComponent<Health>();
            if (h != null)
                h.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        transform.position += move;
        lastPosition = transform.position;
    }
}