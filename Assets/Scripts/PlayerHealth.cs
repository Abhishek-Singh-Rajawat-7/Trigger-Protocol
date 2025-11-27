using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public static int health = 4;
    [SerializeField] TMP_Text playerHealth;
    [SerializeField] GameObject Youwin;
    [SerializeField] GameObject Youlose;
    private GameManager gameManager;

    private void Start()
    {
        health += 16;
        gameManager = FindFirstObjectByType<GameManager>();
        
    }
    private void Update()
    {
        if (health <= 0)
        {
            SelfDestory();
            Youlose.SetActive(true);
        }
        if (health > 0 && GameManager.score == 30)
        {
            Youwin.SetActive(true);
        }
        playerHealth.text = health.ToString("D2");
    }

    public void TakeDamage(int damage)
    {   
        health -= damage;
        Debug.Log("Health " + health);
        if (health <= 0)
        {
            health = 0;
        }
    }

    public void SelfDestory()
    {
        gameManager.ReloadScene();
    }
}
