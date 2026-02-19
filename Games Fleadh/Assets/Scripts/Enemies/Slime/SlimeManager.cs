using UnityEngine;

public class SlimeManager : MonoBehaviour, IFreezable
{
    [HideInInspector] public bool frozen;

    public void OnFreeze() 
    {
        frozen = true;
    }

    public void OnUnfreeze() 
    {
        frozen = false;
    }

}
