using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public void PauseOpen()
    {       
        gameObject.SetActive(true);
        PlayerController.Instance.CanLook = false;
        PlayerController.Instance.LockCursor(false);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        AudioManager.Instance.PlayClic();
        PlayerController.Instance.CanLook = true;
        PlayerController.Instance.LockCursor(true);
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        AudioManager.Instance.PlayClic();
        Application.Quit();
    }
}
