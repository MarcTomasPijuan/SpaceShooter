using UnityEngine;

public class EnemyBulletSemiRight : EnemyBulletBase {

    protected override void MoveBullet() {
        Vector3 direction = new Vector3(0.3f, -0.9f, 0f).normalized;
        transform.position += direction * bulletSpeed * Time.deltaTime;
    }
}
