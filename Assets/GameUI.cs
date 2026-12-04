using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI score;

    private void Update() {
        score.text = "Score:  " + GameState.Instance.score.ToString();
    }
}