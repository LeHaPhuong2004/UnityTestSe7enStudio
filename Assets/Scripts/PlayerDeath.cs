
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField] private MovementManager movementManager;

    [Header("Disable On Death")]
    [SerializeField] private MonoBehaviour[] scriptsToDisable;

    [Header("Death UI")]
    [SerializeField] private GameObject deathPanel;

    private bool isDead = false;

    private void Awake()
    {
        if (movementManager == null)
            movementManager = GetComponent<MovementManager>();

        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log("Player Died!");

        // Kích hoạt trạng thái chết và dừng di chuyển
        if (movementManager != null)
        {
            movementManager.Die();
        }
        else
        {
            Debug.LogError("MovementManager not found!");
        }

        // Disable các script khác nếu cần
        foreach (MonoBehaviour script in scriptsToDisable)
        {
            if (script != null && script != movementManager)
                script.enabled = false;
        }

        if (deathPanel != null)
            deathPanel.SetActive(true);
    }

    public bool IsDead()
    {
        return isDead;
    }
}
