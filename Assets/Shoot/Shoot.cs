using UnityEngine;

public class Shoot : MonoBehaviour {

    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] private float lifetime = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update() {
        transform.position += Vector3.up * Time.deltaTime * bulletSpeed;
    }
}
