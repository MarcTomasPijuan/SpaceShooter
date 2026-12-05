using System.Collections;
using UnityEngine;

public class Enemy2 : EnemyBase {
    protected override void ExecuteEnemyMovement() {
        transform.position += Vector3.right * direction * Time.deltaTime * speed / 2;
        transform.position += Vector3.down * direction * Time.deltaTime * speed / 2;

        if (Mathf.Abs(targetPosition.x - transform.position.x) > 1f) {
            direction *= -1;
        }
    }

    protected override void SetupEnemyShooting() {
        StartCoroutine(Shoot());
    }

    IEnumerator Shoot() {
        while (true) {
            if (hasExecutedIntro) {
                foreach (var bullet in bullets) {
                    Instantiate(bullet, transform.position, Quaternion.identity);
                }
            }

            yield return new WaitForSeconds(1);
        }
    }
}
