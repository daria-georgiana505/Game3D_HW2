using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text soulCounterText;

    [Header("Soul Settings")]
    [SerializeField] private int totalSouls = 5;

    private int collectedSouls = 0;
    private bool gameCompleted = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        objectiveText.text =
            "\nAbsorb the souls of the fallen to grow stronger.";

        UpdateSoulCounter();
    }

    public void CollectSoul()
    {
        if (gameCompleted)
            return;

        collectedSouls++;

        UpdateSoulCounter();

        if (collectedSouls >= totalSouls)
        {
            CompleteGame();
        }
    }

    private void UpdateSoulCounter()
    {
        soulCounterText.text =
            "\n" + collectedSouls + " / " + totalSouls;
    }

    private void CompleteGame()
    {
        gameCompleted = true;

        objectiveText.text =
            "\nAll souls absorbed. Your power has grown.";
    }
}