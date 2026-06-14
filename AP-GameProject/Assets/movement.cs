using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    private PlayerInputActions playerinput;
    private void Awake()
    {
        playerinput = new PlayerInputActions();
        playerinput.Player.Enable();
    }
    void Update()
    {
        
    }
}
