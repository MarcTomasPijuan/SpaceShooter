using UnityEngine;

public class PowerUpBase : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, 5f);
    }

    // Update is called once per frame
    void Update() {
        transform.position += Vector3.down * Time.deltaTime * 2;
    }
}
