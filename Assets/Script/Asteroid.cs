using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed;
    public int health;
    private Transform target;
    private Vector3 direction;

    void Start()
    {
        speed = Random.Range(100f, 200f);
        health = Random.Range(5, 10);
        
        Destroy(gameObject, 40f);
    }

    public void SetTarget(Transform player)
    {
        target = player;
        direction = (target.position - transform.position).normalized;
        transform.forward = direction;
    }

    void Update()
    {
        if (direction == Vector3.zero) return;

        transform.position += direction * speed * Time.deltaTime;
    }
}