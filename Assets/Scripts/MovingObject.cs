using UnityEngine;

public class MovingObject : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float destroyPositionX = -15f;

    private void Update()
    {
        if (GameManager.Instance.IsGameActive)
        {
            MoveObject();
            CheckForDestruction();
        }
    }

    private void MoveObject()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }

    private void CheckForDestruction()
    {
        if (transform.position.x < destroyPositionX)
        {
            Destroy(gameObject);
        }
    }
}
