
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerDeath player = other.GetComponentInParent<PlayerDeath>();

        if (player != null)
        {
            player.Die();
        }
    }
}
