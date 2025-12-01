using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Rigidbody2D _rb;
    private Camera Camera;
    private PlayerShooterController ShooterController;
    private bool mLeft;
    float h;
    float v;

    private void Awake()
    {
        ShooterController = GetComponent<PlayerShooterController>();

        Camera = Camera.main;

        _rb = GetComponent<Rigidbody2D>();
        if (_rb == null)
        {
            _rb = gameObject.AddComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
        }
    }
    private void Update()
    {
        mLeft = Input.GetMouseButtonDown(0);
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");

        if (mLeft)
        {
            Vector3 mouseShot = Input.mousePosition;

            mouseShot.z = -Camera.transform.position.z;

            Vector3 mouseWorldPosition = Camera.ScreenToWorldPoint(mouseShot);

            Vector3 toPosition = mouseWorldPosition - transform.position;

            if (toPosition != Vector3.zero)
            {
                toPosition.Normalize();
            }
            ShooterController.Shoot(toPosition);
        }
    }

    private void FixedUpdate()
    {
        Vector2 PlayerDirection = new Vector2(h, v).normalized * (_speed * Time.fixedDeltaTime);
        _rb.MovePosition(_rb.position + PlayerDirection);
    }
}

