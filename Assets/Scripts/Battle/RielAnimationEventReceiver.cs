using UnityEngine;

public class RielAnimationEventReceiver : MonoBehaviour
{
    RielBoss rielBoss;

    private void Awake()
    {
        rielBoss = GetComponentInParent<RielBoss>();
    }

    public void Dead()
    {
        rielBoss.Dead();
    }
}
