using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class StarManager : MonoBehaviour
{
    [SerializeField] private GameObject star;

    [SerializeField] private TextMeshProUGUI starCountText;

    private Vector3 starSpawnPosition = new Vector3(0f, 2f, 0f);

    private int starCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
        starCount = 0;
        starCountText.text = "Stars: " + starCount.ToString();
    }

    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            Instantiate(star, starSpawnPosition, Quaternion.identity);
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            starCount = 0;
            UpdateStarCountText();
        }
    }

    public void IncrementStarCount()
    {
        starCount++;
        UpdateStarCountText();
    }

    private void UpdateStarCountText()
    {
        starCountText.text = "Stars: " + starCount.ToString();
    }
}
