using UnityEngine;

public class MovingThings : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float destroyPoint = -10f;

    void Update()
    {
        if(GameManager.instance.isGameover) return;

        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        if(transform.position.x <= destroyPoint) Destroy(gameObject);
    }
}
