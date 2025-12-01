using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] public float _speed;
    public Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb == null)
        {
            _rb = gameObject.AddComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
        }
    }

    private void Start()
    {
        Destroy(gameObject, 4f);
    }

    public void SetUp(Vector3 direction)
    {
        _rb.velocity = direction.normalized * _speed;
        //_rb.MovePosition(_rb.position + direction.normalized * (_speed * Time.deltaTime));
    }

    //Magari serve property?

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy)
        {
            enemy.Hit++;
            if (enemy.Hit >= 3)
            {
                enemy.PlayDeathSound();
                Destroy(collision.gameObject);
            }
        }
        Destroy(gameObject);
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
