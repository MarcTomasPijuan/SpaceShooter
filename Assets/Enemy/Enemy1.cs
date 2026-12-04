using UnityEngine;

public class Enemy1 : MonoBehaviour {

    [SerializeField] private float speed = 5f;

    private bool hasExecutedIntro = false;
    private int direction = 1;
    private Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        targetPosition = transform.position + new Vector3(0, -5, 0);
    }

    // Update is called once per frame
    void Update() {
        // If enemy is not in screen 
        if (!hasExecutedIntro) {
            transform.position += Vector3.down * Time.deltaTime * speed;

            if (targetPosition.y > transform.position.y) {
                hasExecutedIntro = true;
            }
        }

        if (hasExecutedIntro) {
            transform.position += Vector3.right * direction * Time.deltaTime * speed;

            if (Mathf.Abs(targetPosition.x - transform.position.x) > 1f) {
                direction *= -1;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        Debug.Log("Hit");

        --GameState.Instance.enemiesOnScreen;

        Destroy(gameObject);
    }

    private Vector3 chooseDirection(Vector3 direction) {
        float x = Random.Range(-1f, 1f);
        float y = Random.Range(-1f, 1f);

        return new Vector3(x, y, 0f).normalized;
    }
}
