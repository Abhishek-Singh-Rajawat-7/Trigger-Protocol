using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject robot;
    [SerializeField] TMP_Text scoreUI;
    [SerializeField] private int reloadTime = 2;
    public Transform[] Spawners;

    public static int score;
    private bool canSpawn = true;

    private void Start()
    {
        StartCoroutine(SpawnWithDelay());
    }

    IEnumerator SpawnWithDelay()
    {
        while (canSpawn)   // stop the entire loop if canSpawn = false
        {
            foreach (Transform point in Spawners)
            {
                // Stop spawning immediately when score hits 3000
                if (score >= 3000)
                {
                    canSpawn = false;
                    yield break;   // exit coroutine completely
                }

                yield return new WaitForSeconds(3f);

                if (canSpawn)
                {
                    Instantiate(robot, point.position, point.rotation);
                }
            }
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreUI.text = score.ToString("D4");
        Debug.Log(score);

        // Stop spawning instantly when score reaches 3000
        if (score >= 3000)
        {
            canSpawn = false;
        }
    }

    public void ReloadScene()
    {
        StartCoroutine(ReloadAfterSec());
    }

    IEnumerator ReloadAfterSec()
    {
        yield return new WaitForSeconds(reloadTime);
        int index = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(index);
    }
}
