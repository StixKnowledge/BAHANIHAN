using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    public void OnSinglePlayerClicked()
    {
        SceneManager.LoadScene("RoleSelectionScene");
    }
}
