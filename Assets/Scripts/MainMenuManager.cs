using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] CanvasGroup _maineMenuButtonsCG;
    [SerializeField] CanvasGroup _quitConfirmationCG;
    [SerializeField] CanvasGroup _settingsMenuCG;
    CanvasGroup _mainMenuCG;
    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit");
    }

    void CanvasGroupSetState(CanvasGroup canvasGroup, bool state)
    {
        canvasGroup.alpha = state ? 1.0f : 0.0f;
        canvasGroup.interactable = state;
        canvasGroup.blocksRaycasts = state;
    }

    void Awake()
    {
        _mainMenuCG = GetComponent<CanvasGroup>();
        OpenMainMenu();
    }
    public void Play()
    {
        CloseMainMenu();
        GameManager.Instance.StartGame();
    }

    public void OpenMainMenu()
    {
        CanvasGroupSetState(_mainMenuCG, true);
    }

    public void CloseMainMenu()
    {
        CanvasGroupSetState(_mainMenuCG, false);
    }

    public void OpenQuitConfirmatio()
    {
        CanvasGroupSetState(_maineMenuButtonsCG, false);
        CanvasGroupSetState(_quitConfirmationCG, true);
    }
    public void CloseQuitConfirmatio()
    {
        CanvasGroupSetState(_quitConfirmationCG, false);
        CanvasGroupSetState(_maineMenuButtonsCG, true);
    }

    public void OpenSettingsMenu()
    {
        CanvasGroupSetState(_maineMenuButtonsCG, false);
        CanvasGroupSetState(_settingsMenuCG, true);
    }
    public void CloseSettingsMenu()
    {
        CanvasGroupSetState(_settingsMenuCG, false);
        CanvasGroupSetState(_maineMenuButtonsCG, true);
    }
}
