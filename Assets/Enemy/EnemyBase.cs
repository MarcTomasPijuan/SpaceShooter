using UnityEngine;

public abstract class EnemyBase : MonoBehaviour {

    [SerializeField] protected GameObject[] bullets;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AudioClip explosionAudio;
    [SerializeField] protected float speed = 5f;

    protected bool hasExecutedIntro = false;
    protected int direction = 1;
    protected Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);
        SetupEnemyShooting();
    }

    // Update is called once per frame
    void Update() {
        // If enemy is not in screen 
        if (!hasExecutedIntro) {
            ExecuteIntro();
        }

        if (hasExecutedIntro) {
            ExecuteEnemyMovement();
        }
    }

    private void ExecuteIntro() {
        transform.position += Vector3.down * Time.deltaTime * speed;

        if (targetPosition.y > transform.position.y) {
            hasExecutedIntro = true;
        }
    }

    protected abstract void ExecuteEnemyMovement();
    protected abstract void SetupEnemyShooting();

    private void OnTriggerEnter2D(Collider2D collision) {

        if (collision.CompareTag("PlayerBullet")) {
            Debug.Log("Hit");
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(explosionAudio, transform.position);
            GameState.Instance.EnemyKilled();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
