using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    [SerializeField] GameObject[] enemies;

    [SerializeField] float enemySetSize;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn() {
        while (true) {

            if (GameState.Instance.enemiesOnScreen <= 0) {
                for (int i = 0; i < enemySetSize; i++) {
                    SpawnSingleEnemy();
                }
            }

            // Check every second to improve performance
            yield return new WaitForSeconds(1);
        }
    }

    private void SpawnSingleEnemy() {
        GameObject randomEnemy = enemies[Random.Range(0, enemies.Length)];

        float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
        float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

        Vector3 spawnPosition = new Vector3(randX, randY, 0f);
        Instantiate(randomEnemy, spawnPosition, Quaternion.identity);

        ++GameState.Instance.enemiesOnScreen;
    }
}
