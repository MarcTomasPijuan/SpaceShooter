using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeToQuit : MonoBehaviour {
    void Update() {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame) {
            Debug.Log("quit");
            Application.Quit();
        }
    }
}