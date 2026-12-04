using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour {

    [Header("Shoot")]
    [SerializeField] GameObject shootPrefab;
    [SerializeField] Transform shootPosition;

    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;

    private Vector2 rawMovement;
    private bool mustShoot;

    private void OnEnable() {
        move.action.Enable();
        shoot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShoot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        transform.position += 10f * Time.deltaTime * (Vector3)rawMovement;

        if (mustShoot) {
            Instantiate(shootPrefab, shootPosition.position, Quaternion.identity);
            mustShoot = false;
        }
    }

    private void OnDisable() {
        move.action.Disable();
        shoot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShoot;
    }

    private void OnMove(InputAction.CallbackContext context) {
        Debug.Log($"OnMove" + context);
        rawMovement = context.ReadValue<Vector2>();
    }
    private void OnShoot(InputAction.CallbackContext context) {
        Debug.Log($"OnShoot" + context);
        mustShoot = true;
    }
}
