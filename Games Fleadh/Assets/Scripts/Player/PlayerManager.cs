using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [HideInInspector] public static PlayerManager Instance;
    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public Animator animator;

    [HideInInspector] public bool paused;
    [HideInInspector] public bool grounded;
    [HideInInspector] public Vector2 gravityDirection;
    [HideInInspector] public Vector2 moveAxis;
    private PauseMenu pauseMenu;


    [HideInInspector] public AudioSource mainAudioSource;

    void Awake()
    {
       /* if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);*/

        rb = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        mainAudioSource = transform.Find("audioSource").GetComponent<AudioSource>();
        pauseMenu = transform.Find("Design/UI").GetComponent<PauseMenu>();

        gravityDirection = Physics2D.gravity.normalized;
        moveAxis = new Vector2(-gravityDirection.y, gravityDirection.x); // swapping x and y values to flip the axis
    }

    public void Pause()
    {
        if (!paused) { pauseMenu.pause(); } else { pauseMenu.unpause(); }
    }
}