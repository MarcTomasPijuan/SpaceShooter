using UnityEngine;

public class EnemyBulletRight : EnemyBulletBase {

    protected override void MoveBullet() {
        transform.position += Vector3.down * Time.deltaTime * bulletSpeed / 2;
        transform.position += Vector3.right * Time.deltaTime * bulletSpeed / 2;
    }
}
