using UnityEngine;

public abstract class EnemyBulletBase : MonoBehaviour {

    [SerializeField] protected float bulletSpeed = 5f;
    [SerializeField] private float lifetime = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update() {
        MoveBullet();
    }

    protected abstract void MoveBullet();
}
