using UnityEngine;

public class BulletTracer : MonoBehaviour
{
    [SerializeField] private float _timeLife = 4;

    public void Init(Vector3 startPos, Vector3 endPos)
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);

        Destroy(gameObject, _timeLife);
    }
}
