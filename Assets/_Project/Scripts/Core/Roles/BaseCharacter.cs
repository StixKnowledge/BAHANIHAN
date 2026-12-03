using UnityEngine;

public class BaseCharacter : MonoBehaviour
{
    [Header("Team & Role Settings")]
    public GameRole CharacterRole;
    public Team CharacterTeam = Team.Blue;
    public bool IsPlayerControlled { get; private set; }

    public virtual void Initialize(bool isPlayer, Team team)
    {
        IsPlayerControlled = isPlayer;
        CharacterTeam = team;

        if (isPlayer)
        {
            SetupPlayerInput();
        }
        else
        {
            SetupNPCAI();
        }
    }

    protected virtual void SetupPlayerInput()
    {
        Debug.Log($"{CharacterRole} initialized as PLAYER.");
    }

    protected virtual void SetupNPCAI()
    {
        Debug.Log($"{CharacterRole} initialized as NPC.");
    }
}