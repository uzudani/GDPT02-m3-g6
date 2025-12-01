using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private AudioClip onDeathSound;
    [SerializeField] private AudioClip loopEnemySound;
    private PlayerController player;
    private int _Hit = 0;
    private AudioSource AudioSource;

    public int Hit { get => _Hit; set => _Hit = value; }


    private void Awake()
    {
        AudioSource = GetComponent<AudioSource>();
        player = FindObjectOfType<PlayerController>();
    }

    private void Start()
    {
        if (loopEnemySound != null)
        {
            AudioSource.clip = loopEnemySound;
            AudioSource.loop = true;
            AudioSource.Play();
        }
    }

    private void Update()
    {
        EnemyMovement();
    }

    private void OnDestroy()
    {
        if (AudioSource != null && AudioSource.isPlaying)
            AudioSource.Stop();
    }

    public void PlayDeathSound()
    {
        if (onDeathSound != null)
        {
            // Uso PlayClipAtPoint per far partire il suono anche se l'Enemy viene distrutto subito
            AudioSource.PlayClipAtPoint(onDeathSound, transform.position);
        }
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
        }
    }
 

        //if (onDeathSound != null && deathSounsSource != null)
        //{
        //    AudioSource.PlayClipAtPoint(onDeathSound, transform.position);
        //}
        ////AudioSource.clip = onDeathSound;
        ////AudioSource.Play();


    private void EnemyMovement()
    {
        if (player != null)
        {
            Vector2 EnemyMovement = Vector2.MoveTowards(transform.position, player.transform.position, _speed * Time.deltaTime);
            transform.position = EnemyMovement;
        }
        //ShortCut
        //transform.position = Vector2.MoveTowards(transform.position, player.transform.position, _speed * Time.deltaTime);
    }
}
