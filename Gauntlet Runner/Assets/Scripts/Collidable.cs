using UnityEngine;

public class Collidable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameManager manager;
    public float moveSpeed = 20f;
    public float timeAmount = 1.5f;
    void Update()
    {
        transform.Translate(0, 0, -moveSpeed *
        Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            manager.AdjustTime(timeAmount);
            Destroy(gameObject);
        }
    }
}
