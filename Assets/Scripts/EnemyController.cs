using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
        FindAnyObjectByType<GameState>().OnShipDestroyed(this.gameObject);
    }
}
