using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void RestartGame()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Hàm mới để thoát trò chơi
    public void QuitGame()
    {
        Debug.Log("Đang thoát trò chơi...");
        Application.Quit(); // Lệnh thoát ứng dụng
    }
}