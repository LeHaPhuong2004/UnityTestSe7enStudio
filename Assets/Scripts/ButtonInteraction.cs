
using UnityEngine;

public class ButtonInteraction : MonoBehaviour, IInteractable
{
    [Header("Platform Settings")]
    [SerializeField] private Transform[] platforms;
    [SerializeField] private Vector3 moveOffset = new Vector3(-2f, 0f, 0f);
    [SerializeField] private float moveSpeed = 2f;

    private Vector3[] closedPositions;
    private Vector3[] openPositions;

    private bool isActivated;

    private void Awake()
    {
        closedPositions = new Vector3[platforms.Length];
        openPositions = new Vector3[platforms.Length];

        for (int i = 0; i < platforms.Length; i++)
        {
            closedPositions[i] = platforms[i].localPosition;
            openPositions[i] = closedPositions[i] + moveOffset;
        }
    }

    private void Update()
    {
        if (!isActivated) return;

        for (int i = 0; i < platforms.Length; i++)
        {
            platforms[i].localPosition = Vector3.Lerp(
                platforms[i].localPosition,
                openPositions[i],
                moveSpeed * Time.deltaTime
            );
        }
    }

    public void Interact()
    {
        Debug.Log("Button Interact được gọi!");

        if (isActivated) return;

        isActivated = true;
    }
    
}
