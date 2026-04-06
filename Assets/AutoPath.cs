using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoPath : MonoBehaviour
{
    public Transform target;
    public Transform player;
    public Transform[] nav_pos;
    public float speed;

    private LineRenderer line;
    private UnityEngine.AI.NavMeshPath path;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        path = new UnityEngine.AI.NavMeshPath();
        speed = 1.5f;
    }

    void Update()
    {
        //target = target_.target;


        Vector2 offset = line.material.mainTextureOffset;
        offset.x -= Time.deltaTime * speed;
        line.material.mainTextureOffset = offset;


        if (!target)
        {
            line.positionCount = 0;
            return;
        }

        if (UnityEngine.AI.NavMesh.CalculatePath(
            player.transform.position,
            target.position,
            UnityEngine.AI.NavMesh.AllAreas,
            path))
        {
            line.positionCount = path.corners.Length;
            line.SetPositions(path.corners);
        }
    }
}
