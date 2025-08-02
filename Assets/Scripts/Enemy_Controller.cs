using UnityEngine;

public class Enemy_Controller : MonoBehaviour
{
    [Header("CharacterProperties")]
    [SerializeField] internal float speed;
    [SerializeField] internal bool alarmMode;
    internal bool isFacingRight = false;

    [Header("Components")]
    [SerializeField] internal Rigidbody2D rb;

}
