using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI score;

    private void Update() {
        score.text = "Wave:  " + GameState.Instance.wave.ToString();
    }
}