using UnityEngine;

public class SlimeManager : MonoBehaviour, IFreezable, IUseDirectionalGravity
{
    [HideInInspector] public bool frozen { get; set; }
    private AttackZone attackZone;
    [HideInInspector] public Vector2 gravityDirection;
    [HideInInspector] public Vector2 moveAxis;


    private void Start()
    {
        attackZone = transform.Find("AttackZone").GetComponent<AttackZone>();
        gravityDirection = Physics2D.gravity.normalized;
        moveAxis = new Vector2(-gravityDirection.y, gravityDirection.x); // swapping x and y values to flip the axis
    }

    public void ApplyGravityDirection(Vector2 newGravityDirection, Vector2 direction)
    {
        gravityDirection = newGravityDirection;
        if (direction != Vector2.up)
        {
            moveAxis = new Vector2(-gravityDirection.y, gravityDirection.x);
        }
    }

    public void OnFreeze() 
    {
        frozen = true;
        GetComponent<SlimeMovement>().enabled = false;
        transform.Find("AttackZone").GetComponent<AttackZone>().enabled = false;
    }

    public void OnUnfreeze() 
    {
        frozen = false;
        GetComponent<SlimeMovement>().enabled = true;
        transform.Find("AttackZone").GetComponent<AttackZone>().enabled = true;
    }

    public void AttackRelay()
    {
        attackZone.Damage();
    }

    public void AttackOverRelay()
    {
        attackZone.AttackOver();
    }
}
