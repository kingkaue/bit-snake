using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Shared base class for player and enemy snake managers
// Owns the tail list and handles tail spawning
public class BaseSnake : MonoBehaviour
{
    public Action<GameObject> OnAddTail;    // Fired when a tail segment is added, movement scripts listen to this

    [SerializeField] protected Collider2D headCollider;
    [SerializeField] protected GameObject[] tailPrefabs;
    [SerializeField] protected List<GameObject> tails = new List<GameObject>();

    protected virtual void Awake()
    {
        if (headCollider == null)
        {
            headCollider = GetComponent<Collider2D>();
        }
    }

    // Instantiates a tail prefab and briefly disables head-tail collision to prevent self-collision
    public void AddTail()
    {
        GameObject tail = Instantiate(tailPrefabs[UnityEngine.Random.Range(0, tailPrefabs.Length)], transform.position, Quaternion.identity);
        tails.Add(tail);
        Collider2D tailCollider = tail.GetComponent<Collider2D>();
        Physics2D.IgnoreCollision(headCollider, tailCollider, true);
        StartCoroutine(DelayCollision(tailCollider));
        OnAddTail?.Invoke(tail);
    }

    // Re-enables collision between the head and the new tail after a short delay
    protected IEnumerator DelayCollision(Collider2D collider)
    {
        yield return new WaitForSeconds(0.5f);
        Physics2D.IgnoreCollision(headCollider, collider, false);
    }
}