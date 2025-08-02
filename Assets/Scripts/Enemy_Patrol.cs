using UnityEngine;

public class Enemy_Patrol : Enemy_Controller
{
    [SerializeField] private Transform[] spots;

    [SerializeField] private float startTime;

    [SerializeField] private float waitTime;

    [SerializeField] private Animator animator;

    void Start()
    {
        waitTime = startTime;
        animator.SetBool("isWalking", true);
    }

    void Update()
    {
        Patrol();
    }

    /*---------Functions-----------*/

    void Patrol()
    {
        if (!alarmMode)
        {
            if (isFacingRight)  // Eğer karakterin yüzü sağa dönükse devam et.
            {
                MiniPatrolFunction(1, false);
            }
            else
            {
                MiniPatrolFunction(0, true);
            }
        }
    }

    /*---------------------------*/

    void MiniPatrolFunction(int WalkSpotIndex , bool FlipBool)
    {
        Walk(WalkSpotIndex);
        if (Vector2.Distance(transform.position, spots[WalkSpotIndex].position) < 0.5f)
        {
            if (waitTime <= 0)
            {
                Flip(FlipBool);
                ChangeWaitTimeAndAnimation();
            }
            else
            {
                MinusWaitTime();
            }
        }
    }

    /*---------------------------*/

    void Flip(bool variable)
    {
        Vector3 scale = transform.localScale;       // Objenin scale değerini scale adlı objeye atadık.
        scale.x *= -1;                              // Scale değerinin x kısmını eksi ile çarptık (ters çevirdik)
        transform.localScale = scale;               // Objenin scale değerini scale değişkenine eşitledik. Bu sayede x kısmı ters çevrilmiş oldu.
        isFacingRight = variable;
    }

    /*---------------------------*/

    void ChangeWaitTimeAndAnimation()
    {
        waitTime = startTime;                       // waitTime'ı startTime'a eşitle. Çünkü karakter döndükten sonra diğer köşede yine bir o kadar beklemesini istiyoruz.
        animator.SetBool("isWalking", true);
    }

    /*---------------------------*/

    void Walk(int spotIndex)
    {
        transform.position = Vector2.MoveTowards(transform.position, spots[spotIndex].position, speed * Time.deltaTime); // Bu objenin pozisyonunu spot[0]'in pozisyonuna eşitle. MoveTowards kullandığımız için bunu aniden değil zaman içerisinde yapacak.
    }

    /*---------------------------*/
    
    void MinusWaitTime()
    {
        waitTime -= Time.deltaTime;                 // waitTime'ı zamanla azalt.
        animator.SetBool("isWalking", false);
    }
    
}
    

