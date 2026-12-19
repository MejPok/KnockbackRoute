using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ReloadCircle : MonoBehaviour
{
    [SerializeField] private float radius = 1f;
    [SerializeField] private int segments = 60;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = false;
        lineRenderer.positionCount = 0;
    }

    public void SetProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        int points = Mathf.Max(2, Mathf.CeilToInt(segments * progress));

        lineRenderer.positionCount = points;

        float angle = progress * 360f;

        for (int i = 0; i < points; i++)
        {
            float currentAngle = (float)i / (points - 1) * angle;

            float x = Mathf.Cos(currentAngle * Mathf.Deg2Rad) * radius;
            float y = Mathf.Sin(currentAngle * Mathf.Deg2Rad) * radius;

            lineRenderer.SetPosition(i, new Vector3(x, y, 0));
        }
    }

    public void Hide()
    {
        lineRenderer.positionCount = 0;
    }
}