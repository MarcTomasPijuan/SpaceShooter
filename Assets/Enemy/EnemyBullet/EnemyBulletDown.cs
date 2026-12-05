using UnityEngine;

public class EnemyBulletDown : EnemyBulletBase {

    protected override void MoveBullet() {
        transform.position += Vector3.down * Time.deltaTime * bulletSpeed;
    }
}
