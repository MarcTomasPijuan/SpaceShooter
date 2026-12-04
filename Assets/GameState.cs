using UnityEngine;
public class GameState : MonoBehaviour {
    public static GameState Instance { get; private set; }

    public int playerHealth = 3;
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
    }
}