using UnityEngine;
public class GameState : MonoBehaviour {
    public static GameState Instance { get; private set; }

    public int playerHealth = 100;
    public int playerMana = 100;
    public int score = 0;
    public bool isGamePaused = false;
    public int enemiesOnScreen = 0;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        playerHealth = 100;
        playerMana = 100;
    }

    public void ResetGame() {
        playerHealth = 100;
        playerMana = 100;
        score = 0;
        isGamePaused = false;
        enemiesOnScreen = 0;
    }
}