using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Script điều khiển di chuyển phi cơ bằng bàn phím (WASD / Mũi tên).
/// </summary>

[System.Serializable]
public class Borders
{
    [Tooltip("Khoảng cách an toàn từ mép màn hình")]
    public float minXOffset = 1.5f, maxXOffset = 1.5f, minYOffset = 1.5f, maxYOffset = 1.5f;
    [HideInInspector] public float minX, maxX, minY, maxY;
}

public class PlayerMoving : MonoBehaviour {

    [Tooltip("Cấu hình giới hạn vùng bay")]
    public Borders borders;
    public float speed = 10f; // Tốc độ di chuyển
    
    Camera mainCamera;
    bool controlIsActive = true; 

    public static PlayerMoving instance; 

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        mainCamera = Camera.main;
        ResizeBorders(); 
    }

    private void Update()
    {
        if (controlIsActive)
        {
            // 1. LẤY ĐẦU VÀO TỪ BÀN PHÍM (WASD / Mũi tên)
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            // 2. TÍNH TOÁN VÀ DI CHUYỂN
            Vector3 movement = new Vector3(horizontal, vertical, 0).normalized;
            transform.position += movement * speed * Time.deltaTime;

            // 3. GIỚI HẠN BIÊN (Giúp máy bay không bay khỏi màn hình)
            transform.position = new Vector3 
                (
                Mathf.Clamp(transform.position.x, borders.minX, borders.maxX),
                Mathf.Clamp(transform.position.y, borders.minY, borders.maxY),
                0
                );
        }
    }

    // Tự động tính toán giới hạn màn hình
    void ResizeBorders() 
    {
        if (mainCamera == null) mainCamera = Camera.main;
        
        borders.minX = mainCamera.ViewportToWorldPoint(Vector2.zero).x + borders.minXOffset;
        borders.minY = mainCamera.ViewportToWorldPoint(Vector2.zero).y + borders.minYOffset;
        borders.maxX = mainCamera.ViewportToWorldPoint(Vector2.right).x - borders.maxXOffset;
        borders.maxY = mainCamera.ViewportToWorldPoint(Vector2.up).y - borders.maxYOffset;
    }
}