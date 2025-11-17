using UnityEngine;

public class Item : MonoBehaviour
{
    public int value = 5;
    public bool isCollected = false;
    public float rotateSpeed = 80f;

    void Update()
    {
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    public void PickUp(Player player)
    {
        if (isCollected) return;
        isCollected = true;
        GameManager.Instance.AddScore(value);
        Destroy(gameObject);
    }
}
