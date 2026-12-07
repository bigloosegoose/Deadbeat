using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField] Health playerHealth;

    void OnEnable() => playerHealth.Died += Restart;
    void OnDisable() => playerHealth.Died -= Restart;

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
