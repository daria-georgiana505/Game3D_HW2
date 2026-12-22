using UnityEngine;

public class SoulOrbMovement : MonoBehaviour
{
    [Header("Floating Settings")]
    [SerializeField] private float floatHeight = 0.2f;
    [SerializeField] private float floatSpeed = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * floatSpeed)
                       * floatHeight;

        transform.localPosition = startPosition
                                + Vector3.up * offset;
    }
}