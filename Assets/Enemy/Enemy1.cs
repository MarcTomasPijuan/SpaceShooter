using UnityEngine;

public class Enemy1 : MonoBehaviour {

    [SerializeField] private float bulletSpeed = -5f;
    [SerializeField] private float lifetime = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update() {
        transform.position += Vector3.up * Time.deltaTime * bulletSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        Debug.Log("Hit");
        Destroy(gameObject);
    }
}
