using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 50;
    public int damage = 10;
    public float speed = 1.5f;
    Transform target;
    public bool isAlive = true;

    void Start()
    {
        var player = FindObjectOfType<Player>();
        if (player != null) target = player.transform;
        GameManager.Instance.enemiesRemaining++;
    }

    void Update()
    {
        if (!isAlive || target == null) return;
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Die();
    }

    void Die()
    {
        if (!isAlive) return;
        isAlive = false;
        GameManager.Instance.AddScore(10);
        GameManager.Instance.RemoveEnemy();
        Destroy(gameObject, 0.1f);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        Player p = col.gameObject.GetComponent<Player>();
        if (p != null) p.TakeDamage(damage);
    }
}
