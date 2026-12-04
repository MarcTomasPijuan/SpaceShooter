using UnityEngine;

public class Enemy1Shoot : EnemyBulletBase {

    protected override void MoveBullet() {
        transform.position += Vector3.down * Time.deltaTime * bulletSpeed;
    }
}
