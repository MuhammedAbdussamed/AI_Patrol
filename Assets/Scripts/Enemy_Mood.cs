using UnityEngine;

public class Enemy_Mood : Enemy_Controller
{
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask layerMask;
    private RaycastHit2D hit;

    void Update()
    {
        animator.SetBool("AlarmMode", alarmMode);

        FovWithFaceTurn();
        DrawLine();

        if (hit.collider != null)
        {
            Debug.Log(hit.collider.name);
            if (hit.collider.CompareTag("Player"))
            {
                AlarmMode();
            }
        }
        else
        {
            alarmMode = false;
        }
    }

    void AlarmMode()
    {
        alarmMode = true;
        Debug.Log("Hey orada ki");
    }

    void FovWithFaceTurn()
    {
        Vector2 direction = transform.localScale.x < 0 ? Vector2.right : Vector2.left;  // localScale.x değeri 0 dan büyük ise Vector2.right yönüne doğru , değil ise left yönüne doğru.
        hit = Physics2D.Raycast(transform.position, direction, 5f , layerMask);                     // belirtilen yöne doğru ışın oluştur.
    }

    void DrawLine()
    {
        Debug.DrawRay(transform.position, (transform.localScale.x < 0 ? Vector2.right : Vector2.left) * 5f, Color.red);    // localScale 0 dan küçükse sağa büyükse sola doğru ışın görselleştirir.
    }
    
}
