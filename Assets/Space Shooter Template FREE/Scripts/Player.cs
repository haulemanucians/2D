using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Cấu hình sức khỏe")]
    public int lives = 3;               
    public GameObject destructionFX;    

    [Header("UI Cấu hình")]
    public GameObject gameOverPanel; // Ô này sẽ hiện ra ở Inspector để bạn kéo bảng vào

    public static Player instance; 

    private void Awake()
    {
        if (instance == null) 
            instance = this;
    }

    public void GetDamage(int damage)   
    {
        lives -= damage; 
        Debug.Log("Số mạng còn lại: " + lives);

        if (lives <= 0)
        {
            lives = 0;
            Destruction();
        }
        else
        {
            StartCoroutine(BlinkEffect());
        }
    }    

    IEnumerator BlinkEffect()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = new Color(1, 0, 0, 0.5f); 
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white; 
        }
    }

    public void Destruction()
    {
        // Tạo hiệu ứng nổ
        if (destructionFX != null)
            Instantiate(destructionFX, transform.position, Quaternion.identity); 

        // HIỆN BẢNG GAME OVER
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); 
        }

        // Dừng thời gian và xóa người chơi
        Time.timeScale = 0; 
        Destroy(gameObject);
    }
}