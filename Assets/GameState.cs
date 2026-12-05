using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameState : MonoBehaviour {

    [SerializeField] AudioClip winSound;

    [SerializeField] int wavesToWin = 5;

    public static GameState Instance { get; private set; }

    public int playerHealth = 100;
    public int playerMana = 100;
    public int wave = 1;
    public bool isGamePaused = false;
    public int enemiesOnScreen = 0;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        ResetGame();
    }

    public void EnemyKilled() {
        --GameState.Instance.enemiesOnScreen;
        if (enemiesOnScreen <= 0) {
            GameState.Instance.wave += 1;
            if (wave > wavesToWin) {
                StartCoroutine(WinSequence());
            }
        }
    }

    private IEnumerator WinSequence() {
        AudioSource[] audioSources = FindObjectsByType<AudioSource>();
        foreach (AudioSource audio in audioSources) {
            audio.Stop();
        }
        AudioSource.PlayClipAtPoint(winSound, transform.position);
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(6f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameWon");
    }

    public void ResetGame() {
        playerHealth = 100;
        playerMana = 100;
        wave = 1;
        isGamePaused = false;
        enemiesOnScreen = 0;
    }
}