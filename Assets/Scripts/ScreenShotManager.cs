using System.Threading;
using UnityEngine;

public class ScreenShotManager : MonoBehaviour
{
    public static ScreenShotManager Instance;
    private InputActions inputActions;
    private static int count = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    
    void Start()
    {
        inputActions = new InputActions();
        inputActions.Enable();
    }

    void Update()
    {
        var input = inputActions.Player;
        bool interact = input.Interact.WasPressedThisFrame();
        bool screenShot = input.Screenshot.WasPressedThisFrame();

        if (screenShot)
        {
            ScreenCapture.CaptureScreenshot("render" + count++ + ".png");
        }
    }

    
}
