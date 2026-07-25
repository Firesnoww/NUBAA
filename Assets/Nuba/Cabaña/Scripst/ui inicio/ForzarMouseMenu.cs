using UnityEngine;

public class ForzarMouseMenu : MonoBehaviour
{
    private void Awake()
    {
        ActivarMouse();
    }

    private void Start()
    {
        ActivarMouse();
    }

    private void OnEnable()
    {
        ActivarMouse();
    }

    private void ActivarMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }
}