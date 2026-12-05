using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour {

    [Header("Shoot")]
    [SerializeField] GameObject shootPrefab;
    [SerializeField] Transform shootPosition;
    [SerializeField] AudioClip shootSound;

    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference bomb;

    [Header("Mana")]
    [SerializeField] float rechargeRate;

    [Header("OnHit")]
    [SerializeField] AudioClip hurtSound;

    private Vector2 rawMovement;

    // Used for flash effect
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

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
        StartCoroutine(FillMana());
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }
    // Update is called once per frame
    void Update() {
        Vector3 newPosition = transform.position + (10f * Time.deltaTime * (Vector3)rawMovement);
        if (!IsOutsideCamera(newPosition)) {
            transform.position = newPosition;
        }
    }

    private IEnumerator FillMana() {
        while (true) {
            GameState.Instance.playerMana = Mathf.Min(GameState.Instance.playerMana + 1, 100);
            yield return new WaitForSeconds(1 / rechargeRate);
        }
    }

    private bool IsOutsideCamera(Vector3 position) {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(position);

        return viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1;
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
        rawMovement = context.ReadValue<Vector2>();
    }
    private void OnShoot(InputAction.CallbackContext context) {
        if (GameState.Instance.playerMana > 20) {
            GameState.Instance.playerMana -= 20;
            AudioSource.PlayClipAtPoint(shootSound, transform.position);
            Instantiate(shootPrefab, shootPosition.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {

        if (collision.CompareTag("EnemyBullet")) {
            Debug.Log("Damage");
            Destroy(collision.gameObject);
            AudioSource.PlayClipAtPoint(hurtSound, transform.position);
            Flash();
            GameState.Instance.playerHealth -= 30;
            if (GameState.Instance.playerHealth < 0) {
                SceneManager.LoadScene("GameOver");
            }
        }
    }

    public void Flash() {
        if (flashCoroutine != null) {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect() {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = originalColor;
        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = originalColor;
        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);

        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }
}
