using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button respawnButton;

    private void OnEnable()
    {
        playerHealth.Died += Show;
        respawnButton.onClick.AddListener(Respawn);
    }

    private void OnDisable()
    {
        playerHealth.Died -= Show;
        respawnButton.onClick.RemoveListener(Respawn);
    }

    private void Show()
    {
        panel.SetActive(true);
    }

    private void Respawn()
    {
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
