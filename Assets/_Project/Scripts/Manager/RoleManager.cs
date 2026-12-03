using UnityEngine;
using UnityEngine.SceneManagement;

public class RoleManager : MonoBehaviour
{
    public static RoleManager Instance { get; private set; }

    public GameRole SelectedPlayerRole { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SelectRoleAndStart(GameRole role)
    {
        SelectedPlayerRole = role;
        // Loads the main gameplay scene. Ensure "GameplayScene" is added to Build Settings.
        SceneManager.LoadScene("GameScene");
    }
}