using UnityEngine;
using UnityEngine.UI;

public class RoleSelectionUI : MonoBehaviour
{
    [SerializeField] private Button driverButton;
    [SerializeField] private Button engineerButton;
    [SerializeField] private Button throwerButton;

    private void Awake()
    {
        driverButton.onClick.AddListener(() => SelectRole(GameRole.Driver));
        engineerButton.onClick.AddListener(() => SelectRole(GameRole.Engineer));
        throwerButton.onClick.AddListener(() => SelectRole(GameRole.Thrower));
    }

    private void SelectRole(GameRole role)
    {
        RoleManager.Instance.SelectRoleAndStart(role);
    }
}