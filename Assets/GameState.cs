using UnityEngine;
using UnityEngine.SceneManagement;
public class GameState : MonoBehaviour {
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
                SceneManager.LoadScene("GameWon");
            }
        }
    }

    public void ResetGame() {
        playerHealth = 100;
        playerMana = 100;
        wave = 1;
        isGamePaused = false;
        enemiesOnScreen = 0;
    }
}