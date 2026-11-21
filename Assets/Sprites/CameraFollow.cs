using UnityEngine;
using UnityEngine.Events;

public class CameraFollow : MonoBehaviour
{
    //Target camera follow
    [SerializeField] protected Transform target;
    [SerializeField] protected Vector3 offset = new Vector3(0f, 3f, -10f);
    [SerializeField] protected float smooth_speed = 6f;
    [SerializeField] protected UnityEvent on_target_set;

    protected Vector3 current_velocity = Vector3.zero;
    
    public virtual void SetTarget(Transform new_target)
    {
        //Assign new target and fire event
        target = new_target;
        on_target_set?.Invoke();
    }

    protected virtual void LateUpdate()
    {
        //Exit early if no target is assigned
        if (target == null)
        {
            return;
        }
        
        //Move smoothly
        Vector3 desired_position = target.position + offset;
        float smooth_time = smooth_speed > 0f ? 1f / smooth_speed : 0.1f;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desired_position,
            ref current_velocity,
            smooth_time
        );
    }
}
