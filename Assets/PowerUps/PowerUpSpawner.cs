using System.Collections;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour {
    [SerializeField] GameObject[] powerUps;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn() {

        //Wait random time for first power up to spawn
        yield return new WaitForSeconds(Random.Range(0, 5));

        while (true) {

            GameObject randomPowerUp = powerUps[Random.Range(0, powerUps.Length)];

            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 spawnPosition = new Vector3(randX, randY, 0f);
            Instantiate(randomPowerUp, spawnPosition, Quaternion.identity);

            // Check every second to improve performance
            yield return new WaitForSeconds(5);
        }
    }
}
