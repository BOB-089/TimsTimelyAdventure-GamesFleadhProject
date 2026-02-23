using UnityEngine;

public class StickmanManager : MonoBehaviour, IFreezable, IUseDirectionalGravity
{
    [HideInInspector] public bool frozen { get; set; }
    //private AttackZone attackZone;
    private EnemyAI enemyAI;
    [HideInInspector] public Vector2 gravityDirection;
    [HideInInspector] public Vector2 moveAxis;


    private void Start()
    {
        //attackZone = transform.Find("AttackZone").GetComponent<AttackZone>();
        enemyAI = GetComponent<EnemyAI>();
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
        enemyAI.enabled = false;
        //attackZone.enabled = false;
    }

    public void OnUnfreeze()
    {
        frozen = false;
        enemyAI.enabled = true;
        //attackZone.enabled = true;
    }

    public void AttackRelay()
    {
        //attackZone.Damage();
    }

    public void AttackOverRelay()
    {
        //attackZone.AttackOver();
    }
}