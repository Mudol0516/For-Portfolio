using UnityEngine;

public class GroundMovement : MonoBehaviour
{
    public float moveSpeed = 8f;

    private float groundWidth;
    private float groundOffset;

    const float FIRST_POSITION = -6.6f;

    void Start()
    {
        BoxCollider2D boxCollider2D = GetComponent<BoxCollider2D>();

        groundWidth = boxCollider2D.bounds.size.x;
        groundOffset = -groundWidth + FIRST_POSITION;


        //Debug.Log(groundWidth);
    }

    void Update()
    {
        if(GameManager.instance.isGameover) return;

        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        if(groundOffset >= transform.position.x) 
        {
            transform.position += Vector3.right * groundWidth * 6;
        }
    }
}
