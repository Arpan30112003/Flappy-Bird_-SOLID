using UnityEngine;

public class PipeDestroyer : MonoBehaviour {

    [SerializeField] private PipeSpawner pipeSpawner;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Pipe")) {
            pipeSpawner.ReturnObjectToPool(collision.gameObject);
        }
    }
}