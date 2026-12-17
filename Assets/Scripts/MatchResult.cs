using UnityEngine;

// Basic last-player-standing result check for a small prototype scene.
public class MatchResult : MonoBehaviour
{
    public Transform player;
    public SimpleBot[] bots;
    public GameObject winPanel;
    public GameObject losePanel;
    bool finished;

    void Update()
    {
        if (finished || !player) return;
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth && playerHealth.CurrentHealth <= 0) {
            Finish(false); return;
        }
        bool anyAlive = false;
        if (bots != null) {
            foreach (var bot in bots) {
                if (bot && bot.GetComponent<Health>() &&
                    bot.GetComponent<Health>().CurrentHealth > 0) { anyAlive = true; break; }
            }
        }
        if (!anyAlive && bots != null && bots.Length > 0) Finish(true);
    }

    void Finish(bool won)
    {
        finished = true;
        if (winPanel) winPanel.SetActive(won);
        if (losePanel) losePanel.SetActive(!won);
        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
