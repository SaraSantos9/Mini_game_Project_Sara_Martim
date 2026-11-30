
using UnityEngine;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    private VisualElement mainMenu;
    private VisualElement pauseMenu;
    private VisualElement creditsMenu;

    private void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        mainMenu = root.Q<VisualElement>("MainMenu");
        pauseMenu = root.Q<VisualElement>("PauseMenu");
        creditsMenu = root.Q<VisualElement>("CreditsMenu");

        root.Q<Button>("StartButton").clicked += StartGame;
        root.Q<Button>("CreditsButton").clicked += OpenCredits;
        root.Q<Button>("MainExitButton").clicked += ExitGame;

        root.Q<Button>("ContinueButton").clicked += ContinueGame;
        root.Q<Button>("PauseExitButton").clicked += ExitGame;

        root.Q<Button>("CloseCreditsButton").clicked += CloseCredits;
    }

    private void StartGame()
    {
        mainMenu.AddToClassList("hidden");
        Time.timeScale = 1f;
    }

    private void OpenCredits()
    {
        mainMenu.AddToClassList("hidden");
        creditsMenu.RemoveFromClassList("hidden");
    }

    private void CloseCredits()
    {
        creditsMenu.AddToClassList("hidden");
        mainMenu.RemoveFromClassList("hidden");
    }

    private void ContinueGame()
    {
        pauseMenu.AddToClassList("hidden");
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        pauseMenu.RemoveFromClassList("hidden");
        Time.timeScale = 0f;
    }

    private void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
