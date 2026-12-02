using System.Drawing;
using UnityEngine;
public enum Rarity
{
    common,
    uncommon,
    rare
}

// Add an enum to represent an item's rarity.

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.
    [SerializeField] private Rarity _rarity;
    [SerializeField] private AudioClip _exposionSFX;
    private bool _wasKicked;
    private GameController _gameController;
    public Rarity ItemRarity => _rarity;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.
        _wasKicked = true;
        // Add the input force to the rigidbody to make the item fly.
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
        Debug.Log(force);
        // Let the GameController know this object was kicked.
        _gameController.Kicked(this);
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
        if(_wasKicked == true)
        {
            Explode();
        }
        
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        GameObject explosion = Instantiate(_explosionVfxPrefab, transform.position, transform.rotation);
        explosion.transform.position = transform.position;
        explosion.gameObject.SetActive(true);
        //Create the explosion VFX.
        
        Destroy(explosion, 0.8f);
        // Destroy this item.
        gameObject.SetActive(false);
    }
}
