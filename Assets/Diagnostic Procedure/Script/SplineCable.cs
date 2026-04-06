using UnityEngine;
using UnityEngine.Splines;

public class SplineCable : MonoBehaviour
{
    public SplineContainer spline;
    public Transform startTarget;
    public Transform endTarget;
    public Transform adjustTarget;

    [Range(0f, 1f)]
    public float slack = 0.4f;

    Vector3 mid1Vel, mid2Vel;

    void LateUpdate()
    {
        if (!spline || spline.Splines.Count == 0) return;

        Spline s = spline.Splines[0];

        // 🔥 WORLD → LOCAL spline
        Vector3 start = spline.transform.InverseTransformPoint(startTarget.position);
        Vector3 end = spline.transform.InverseTransformPoint(endTarget.position);
        Vector3 adjust = spline.transform.InverseTransformPoint(adjustTarget.position);

        float dist = Vector3.Distance(start, end);
        Vector3 dir = (end - start).normalized;

        Vector3 targetMid1 = start + dir * dist * 0.33f;
        Vector3 targetMid2 = start + dir * dist * 0.66f;

        Vector3 gravity = Vector3.down * dist * slack;
        targetMid1 += gravity;
        targetMid2 += gravity;

        Vector3 mid1 = Vector3.SmoothDamp(s[1].Position, targetMid1, ref mid1Vel, 0.12f);
        Vector3 mid2 = Vector3.SmoothDamp(s[2].Position, targetMid2, ref mid2Vel, 0.12f);

        s.SetKnot(0, new BezierKnot(adjust));
        s.SetKnot(1, new BezierKnot(start));
        s.SetKnot(2, new BezierKnot(mid1));
        s.SetKnot(3, new BezierKnot(mid2));
        s.SetKnot(4, new BezierKnot(end));
    }
}
