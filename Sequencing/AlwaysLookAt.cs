using UnityEngine;


/// <summary>
/// 
/// </summary>

public class AlwaysLookAt : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private Transform target;
    [SerializeField] private bool rotate = true;

    public void Rotate(bool rotate) => this.rotate = rotate;
    public void Target(Transform target) => this.target = target;

    private void Update()
    {
        if (!rotate)
        {
            return;
        }

        if (target == null)
        {
            Log.Warn(this, "No target found.");
            return;
        }

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.01f)
        {
            return;
        }

        Quaternion rotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, 
            rotation, 
            speed * Time.deltaTime
        );
    }
}
