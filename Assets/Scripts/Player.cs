using UnityEngine;
using static UnityEditor.Progress;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public int health = 100;
    public int attackPower = 25;
    public Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleInput();
    }

    void FixedUpdate()
    {
        Move();
    }

    void HandleInput()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(h, v).normalized;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    void Move()
    {
        if (rb != null) rb.velocity = moveInput * speed;
    }

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.9f);
        foreach (var hit in hits)
        {
            Enemy e = hit.GetComponent<Enemy>();
            if (e != null) e.TakeDamage(attackPower);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        UIManager.Instance?.UpdateHealth(health);
        if (health <= 0) Die();
    }

    public int GetHealth()
    {
        return health;
    }

    void Die()
    {
        Debug.Log("Player died");
        gameObject.SetActive(false);
        GameManager.Instance.EndGame(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Item it = other.GetComponent<Item>();
        if (it != null)
        {
            it.PickUp(this);
        }
    }
}

