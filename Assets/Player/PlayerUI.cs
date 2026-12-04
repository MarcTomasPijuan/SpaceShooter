using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour {

    [SerializeField] private Image hp;
    [SerializeField] private Image mana;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        GameState state = GameState.Instance;

        hp.fillAmount = state.playerHealth / 100f;
        mana.fillAmount = state.playerMana / 100f;
    }
}
