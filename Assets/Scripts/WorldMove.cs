using UnityEngine;

public class WorldMove : MonoBehaviour
{
    public float speed = 3f;
    private bool isGameOver = false;

    void Update()
    {
        if (isGameOver) return;
        transform.position += Vector3.left * speed * Time.deltaTime;
    }

    public void StopMovement()
    {
        isGameOver = true;
    }
}
