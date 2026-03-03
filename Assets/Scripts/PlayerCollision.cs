using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour {
    
    public event EventHandler OnColliding;

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.TryGetComponent<IScore>(out IScore score)) {
            score.IncrementScore();
        }
    }
    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("Obstacle")) {
            OnColliding?.Invoke(this, EventArgs.Empty);
        }
    }

}