using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;  
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] Rigidbody2D _rigidbody2D;
    [SerializeField] CapsuleCollider2D _capsuleCollider2D;
    [SerializeField] Animator _animator;
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    [SerializeField] private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 
    public void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.left * _speed * Time.deltaTime);
            _facingLeft = true;
            _animator.SetBool("walking", true);
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.right * _speed * Time.deltaTime);
            _facingLeft = false;
            _animator.SetBool("walking", true);
        }
        else
        {
            _animator.SetBool("walking", false);
        }

        if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) && _isGrounded)
        {
            _rigidbody2D.linearVelocityY = _jump;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!_animator.GetBool("kicked"))
            {
                Kick();
            }
        }

        if (_facingLeft)
        {
            _spriteRenderer.flipX = true;
        }
        else
        {
            _spriteRenderer.flipX = false;
        }
        _animator.SetBool("jumped", _rigidbody2D.linearVelocityY > 0.0f);
    }


    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("kicked");
        // Either activate left or right kick based on character facing
        if (!_facingLeft)
        {
            transform.Find("KickHitboxRight").gameObject.SetActive(true);
        }
        else
        {
            transform.Find("KickHitboxLeft").gameObject.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Platform") && _rigidbody2D.linearVelocityY >= -0.5f && _rigidbody2D.linearVelocityY < 0.5f)
        {
            _isGrounded = true;
        }
        else if (collision.transform.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Ground") || collision.transform.CompareTag("Platform"))
        {
            _isGrounded = false;
        }
    }
}
