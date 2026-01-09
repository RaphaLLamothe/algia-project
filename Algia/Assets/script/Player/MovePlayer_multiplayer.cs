using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
public class MovePlayer_multiplayer : MonoBehaviour
{

    public SpriteRenderer rd;

    public Rigidbody2D rb;
    public float Speed;

    public bool CanMove;

    private float Horizontal;
    private Vector3 velocity = Vector3.zero;

    public bool isJumping;
    public int jumpForce;
    public bool isGrounded;
    public Transform isGroundCheck;
    public Transform rad;
    public LayerMask CollisionLayer;
    public bool scene { get; set; }
    private Vector2 Movement;

    private PhotonView pv;


    private void Start()
    {
        pv = GetComponent<PhotonView>();
        CanMove = true;
    }

    public void setScene(bool val)
    {
        scene = val;
    }

    public void Update()
    {
        if (!pv.IsMine) return;
        scene = SceneManager.GetActiveScene().name == "Map base";
        if (CanMove)
        {
            if (scene == false)
            {
                rb.gravityScale = 2;
                Speed = 400;
                jumpForce = 500;
                isGrounded = Physics2D.OverlapCircle(isGroundCheck.position, (isGroundCheck.position.y - rad.position.y), CollisionLayer);
                if (Input.GetButtonDown("Jump") && isGrounded)
                {
                    isJumping = true;
                }
                Flip(rb.velocity.x);
            }
            else
            {
                Speed = 10;
                rb.gravityScale = 0;
                Movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            }
        }
        else
        {
            Speed = 0;
        }

    }

    public void FixedUpdate()
    {
        if (scene == false)
        {
            Horizontal = Input.GetAxis("Horizontal") * Time.deltaTime * Speed;
            
            Move(Horizontal);

            float characterVelocity = Mathf.Abs(rb.velocity.x);
        }
        else if (scene)
        {
            rb.velocity = Movement * Speed;
        }
    }

    public void Move(float horizontal)
    {

        Vector3 targetVelocity = new Vector2(horizontal, rb.velocity.y);
        rb.velocity = Vector3.SmoothDamp(rb.velocity, targetVelocity, ref velocity, .05f);

        if (isJumping)
        {
            rb.AddForce(new Vector2(0f, jumpForce));
            isJumping = false;
        }
    }


    void Flip(float _velocity)
    {
        if (scene == false)
        {
            if (_velocity > 0.3f)
            {
                pv.RPC("Flip_rpc", RpcTarget.All, false);
            }
            else if (_velocity < -0.3f)
            {
                pv.RPC("Flip_rpc", RpcTarget.All, true);
            }
        }
    }

    [PunRPC]
    void Flip_rpc(bool ok)
    {
        var wp = GetComponent<weapons>();
        rd.flipX = ok;
        wp.Spear(wp.spear);
        wp.Bow(wp.bow);
        wp.Sword(wp.sword);


    }
}