using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour {
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;

    private void OnEnable() {
        move.action.Enable();
        shoot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        transform.position += (Vector3)rawMovement * 10f * Time.deltaTime;
    }

    private void OnDisable() {
        move.action.Disable();
        shoot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
    }

    Vector2 rawMovement;

    private void OnMove(InputAction.CallbackContext context) {
        Debug.Log($"OnMove" + context);
        rawMovement = context.ReadValue<Vector2>();
    }
}
