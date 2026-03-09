using UnityEngine;

public class BackgroundMovement : MonoBehaviour
{
    public float moveSpeed = 1f;

    private float backgroundWidth;

    void Start()
    {
        BoxCollider2D bgCollider = GetComponent<BoxCollider2D>();
        backgroundWidth = bgCollider.bounds.size.x;
    }

    void Update()
    {
        if(GameManager.instance.isGameover) return;

        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        if (transform.position.x <= -backgroundWidth)
        {
            transform.position += Vector3.right * backgroundWidth * 2;
        }
    }
}
