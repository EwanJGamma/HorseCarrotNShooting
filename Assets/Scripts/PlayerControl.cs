using System;
using UnityEngine;
using UnityEngine.Pool;

public class PlayerControl : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] private float horseSpeed;
    [SerializeField] private float jumpHeight;
    [SerializeField] private CarrotProjectile carrotProjectile;
    [SerializeField] private float spitSpeed = 20f;
    [SerializeField] public float spitCooldown = 1f;
    private IObjectPool<CarrotProjectile> objectPool;
    private int carrotHunger = 0;
    public int carrotChunks = 0;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    //rb based movement
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        rb.MovePosition(rb.position + movement * horseSpeed * Time.fixedDeltaTime);

        if (Input.GetButton("Spit"))
        
        {
             
        }
    }


    //Script for Jumping without using transform.position
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
    }

    public void increasecarrotHunger()
    {
        carrotHunger++;
    }
}
