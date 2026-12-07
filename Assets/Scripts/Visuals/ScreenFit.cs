using UnityEngine;

// The game is drawn for 16:9 (640x360 pixel art). On a screen with another shape, such as 16:10,
// fullscreen uses the largest 16:9 size that fits and Unity adds black bars around it.
// So the menus and the camera show the same picture on every monitor.
public static class ScreenFit
{
    public static void SetFullscreen()
    {
        int width = Display.main.systemWidth;
        int height = Display.main.systemHeight;

        // Leave screens that are 16:9 within 1% alone, such as 1366x768
        int tolerance = height * 16 / 100;
        if (width * 9 > height * 16 + tolerance) width = height * 16 / 9;         // wider, like 21:9
        else if (height * 16 > width * 9 + tolerance) height = width * 9 / 16;    // taller, like 16:10

        Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
    }

#if !UNITY_EDITOR && !UNITY_WEBGL
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnGameStart()
    {
        if (Screen.fullScreen) SetFullscreen();
    }
#endif
}
