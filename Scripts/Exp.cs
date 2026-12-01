using System;
using UnityEngine;
using UnityEngine.Pool;

public class Exp : MonoBehaviour
{
    [SerializeField] private float expAmount = 10f;
    private IObjectPool<Exp> expPool;
    
    // Flag to prevent double release when multiple colliders detect the same hit
    private bool bIsReleased = false;
    public void SetIsReleased(bool value) => bIsReleased = value;
    public IObjectPool<Exp> ExpPool { set => expPool = value; }

    // Gives exp to the player on contact, then returns object to the pool
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (bIsReleased) return;
            bIsReleased = true;
            PlayerLevelManager.Instance.AddExp(expAmount);
            expPool.Release(this);
        }
    }

    // Sets the exp value
    public void SetExpValue(float value)
    {
        expAmount = value;
    }
}