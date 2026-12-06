using UnityEngine;

public class EndingsShowcaseManager : MonoBehaviour
{
    public void BackToMainMenu()
    {
        SceneFader.Load("MainMenuScene");
    }
}
