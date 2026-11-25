using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.right;

    [SerializeField] private float _lifeTimer;
    // Add a member variable to represent the timer.

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        _lifeTimer =_lifetime * Time.deltaTime;
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out
    private void Update()
    {
        _lifeTimer -= Time.deltaTime;
        if(_lifeTimer <= 0.0f)
        {
            gameObject.SetActive(false);
        }
    }
    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Kickable kickable = collision.gameObject.GetComponent<Kickable>();
        if( kickable != null)
        { 
        kickable.Kick(_kickAmount);
        }
        }
        
}