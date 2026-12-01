using UnityEngine;

public class FallGameOver : MonoBehaviour
{
    public GameObject restartCanvas;
    public float fallY = -10f;

    private bool shown = false;

    void Start()
    {
        restartCanvas.SetActive(false);
    }

    void Update()
    {
        if (!shown && transform.position.y < fallY)
        {
            shown = true;
            restartCanvas.SetActive(true);
        }
    }
}