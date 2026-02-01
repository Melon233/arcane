using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -20f;
    public float jumpForce = 8f;

    CharacterController controller;
    Vector3 velocity;

    public Keyboard keyboard = new();
    public Animator animator;
    public AudioSource audioSource;
    public AudioClip bgm;
    public Vector3 lastPos;
    public GameObject onWhichDragger;
    public bool isOnDragger;
    public Material mat;
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = bgm;
        audioSource.Play();
        lastPos = transform.position;
        mat.SetColor("_FogColor", new Color32(137, 203, 168, 255));
    }

    void Update()
    {
        bool isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        if (h > 0 && v > 0)
        {
            transform.rotation = Quaternion.Euler(0, 45, 0);
        }
        else if (h < 0 && v > 0)
        {
            transform.rotation = Quaternion.Euler(0, -45, 0);
        }
        else if (h > 0 && v < 0)
        {
            transform.rotation = Quaternion.Euler(0, 135, 0);
        }
        else if (h < 0 && v < 0)
        {
            transform.rotation = Quaternion.Euler(0, -135, 0);
        }
        else if (h != 0 && v == 0)
        {
            transform.rotation = Quaternion.Euler(0, h > 0 ? 90 : -90, 0);
        }
        else if (h == 0 && v != 0)
        {
            transform.rotation = Quaternion.Euler(0, v > 0 ? 0 : 180, 0);
        }

        if (!CliffDetect())
        {
            Vector3 move = Vector3.right * h + Vector3.forward * v;
            lastPos = transform.position;

            controller.Move(move * moveSpeed * Time.deltaTime);
        }
        else
        {
            controller.Move((lastPos - transform.position));
        }
        if (h != 0 || v != 0)
        {
            animator.Play("Walk");
        }
        else
        {
            animator.Play("Idle");
        }

        // if (isGrounded && Input.GetButtonDown("Jump"))
        // {
        //     velocity.y = jumpForce;
        // }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private bool CliffDetect()
    {
        Ray ray1 = new Ray(transform.position + Vector3.forward * 0.1f, Vector3.down);
        Ray ray2 = new Ray(transform.position + Vector3.back * 0.1f, Vector3.down);
        Ray ray3 = new Ray(transform.position + Vector3.left * 0.1f, Vector3.down);
        Ray ray4 = new Ray(transform.position + Vector3.right * 0.1f, Vector3.down);

        var hasHit1 = Physics.Raycast(ray1, out var hit1, 3f);
        var hasHit2 = Physics.Raycast(ray2, out var hit2, 3f);
        var hasHit3 = Physics.Raycast(ray3, out var hit3, 3f);
        var hasHit4 = Physics.Raycast(ray4, out var hit4, 3f);

        if (hasHit1 || hasHit2 || hasHit3 || hasHit4)
        {
            if (hasHit1 && hit1.collider.gameObject.layer == LayerMask.NameToLayer("Dragger"))
            {
                onWhichDragger = hit1.collider.gameObject;
                isOnDragger = true;
                gameObject.GetComponent<Dragger>().selfOnWhichDragger = onWhichDragger;
            }
            else if (hasHit2 && hit2.collider.gameObject.layer == LayerMask.NameToLayer("Dragger"))
            {
                onWhichDragger = hit2.collider.gameObject;
                isOnDragger = true;
                gameObject.GetComponent<Dragger>().selfOnWhichDragger = onWhichDragger;
            }
            else if (hasHit3 && hit3.collider.gameObject.layer == LayerMask.NameToLayer("Dragger"))
            {
                onWhichDragger = hit3.collider.gameObject;
                isOnDragger = true;
                gameObject.GetComponent<Dragger>().selfOnWhichDragger = onWhichDragger;
            }
            else if (hasHit4 && hit4.collider.gameObject.layer == LayerMask.NameToLayer("Dragger"))
            {
                onWhichDragger = hit4.collider.gameObject;
                isOnDragger = true;
                gameObject.GetComponent<Dragger>().selfOnWhichDragger = onWhichDragger;
            }
            else
            {
                if (onWhichDragger != null)
                {
                    if (onWhichDragger.TryGetComponent<Dragger>(out var dragger))
                    {
                        dragger.selfOnWhichDragger = null;
                    }

                }
                onWhichDragger = null;
                isOnDragger = false;
            }
        }
        if (!hasHit1 || !hasHit2 || !hasHit3 || !hasHit4)
            return true;
        return false;
    }
}

// namespace Xuan.Presentaion
// {
//     public class Player : MonoBehaviour
//     {
//         private GameplayPb.Player player = new()
//         {
//             Transform = new()
//         };

//         private void Start()
//         {
//         }

//         private void Update()
//         {
//         }

//         private void FixedUpdate()
//         {
//             player.Transform.Pos = transform.position.ToNetVector3();
//             Bootloader.Instance.networkModule.Send(1, new UpdateTransformReq()
//             {
//                 Transform = player.Transform,
//             });
//         }
//     }
// }