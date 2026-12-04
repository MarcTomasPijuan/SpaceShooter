using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour {
    [SerializeField] GameObject enemyPrefab;

    [SerializeField] float spawnTime;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn() {
        while (true) {
            yield return new WaitForSeconds(spawnTime);

            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 spawnPosition = new Vector3(randX, randY, 0f);
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
