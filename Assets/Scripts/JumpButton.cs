using UnityEngine;
using UnityEngine.UI;

public class JumpButton : MonoBehaviour
{
    private Button button;
    private PlayerMovement playerMovement;

    void Start()
    {
        button = GetComponent<Button>();
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        
        if (button != null)
        {
            button.onClick.AddListener(OnJumpButtonPressed);
        }
    }

    void OnJumpButtonPressed()
    {
        if (playerMovement != null)
        {
            playerMovement.TriggerJump();
        }
    }
}
