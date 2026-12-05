using UnityEngine;

public class EnemyBulletLeft : EnemyBulletBase {

    protected override void MoveBullet() {
        transform.position += Vector3.down * Time.deltaTime * bulletSpeed / 2;
        transform.position += Vector3.left * Time.deltaTime * bulletSpeed / 2;
    }
}
