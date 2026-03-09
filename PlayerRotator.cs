using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerRotator : MonoBehaviour
{
    public float rotationSpeed = 360f;
    public float boostSpeed = 2f;
    public float boostrestoreSpeed = 4f;
    public float minBoostSpeed = 1f;
    public float toZeroSpeed = 20f;
    
    private PlayerController playerController;
    private float startAngle;
    private float targetAngle;
    private float currentRotateSpeed;
    private bool didJump;

    void Start()
    {
        playerController = GetComponentInParent<PlayerController>();

        currentRotateSpeed = boostSpeed;
        didJump = false;
    }

    void Update()
    {
        //Debug.Log(currentRotateSpeed);
        if(GameManager.instance.isGameover) return;

        if(playerController.IsInput && !playerController.IsGrounded) didJump = true;

        if(didJump && !playerController.IsGrounded)
        {
            currentRotateSpeed = Mathf.Lerp(currentRotateSpeed, minBoostSpeed, boostrestoreSpeed * Time.deltaTime);

            targetAngle += -rotationSpeed * currentRotateSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);
        }
        else if(playerController.IsGrounded)
        {
            currentRotateSpeed = boostSpeed;
            didJump = false;
            
            startAngle = Mathf.Round(targetAngle / 90f) * 90f;
            targetAngle = Mathf.LerpAngle(transform.eulerAngles.z, startAngle, toZeroSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);
        }

        
    }
}
