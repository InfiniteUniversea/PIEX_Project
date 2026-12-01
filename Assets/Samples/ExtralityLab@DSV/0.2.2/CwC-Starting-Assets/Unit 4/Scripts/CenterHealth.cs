using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CenterHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public GameObject restartButton;

    private bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;
        currentHealth = maxHealth;
        isDead = false;
        restartButton.SetActive(false);
        UpdateText();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage();
            Destroy(collision.gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage();
            Destroy(other.gameObject);
        }
    }

    void TakeDamage()
    {
        if (isDead) return;

        currentHealth--;
        UpdateText();

        if (currentHealth <= 0)
        {
            isDead = true;
            restartButton.SetActive(true);
            Debug.Log("Center ball destroyed. Game over.");
        }
    }

    void UpdateText()
    {
        if (healthText != null)
            healthText.text = "HP: " + currentHealth;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}