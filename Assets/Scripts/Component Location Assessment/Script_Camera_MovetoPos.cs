using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_Camera_MovetoPos : MonoBehaviour
{
    public Transform[] waypoints; // Array of waypoints for the camera to follow.
    public float moveSpeed = 2f; // Speed of camera movement.
    public int[] destination; // Speed of camera movement.

    [SerializeField] private int currentWaypointIndex = 0; // Index of the current waypoint.
    public Dictionary<int, int> target_waypoint = new Dictionary<int, int>();
   
  
   
    private void Start()
    {
        for (int i = 0; i < destination.Length; i++)
        {
            target_waypoint.Add(i, destination[i]);
        }
    }

    void Update()
    {
        int target_waypoint_run = GetWaypointTarget(Component_Location_Assessment.num_quest);
        //int target_waypoint_run = GetWaypointTarget(Script_Component_Identification3.ID_OnSelect_Prev);
        MoveCameraToWaypoint(target_waypoint_run);


        var anglePosx = transform.localEulerAngles.x;
        var anglePosy = transform.localEulerAngles.y;
        var anglePosz = transform.localEulerAngles.z;
        anglePosx = Mathf.LerpAngle(transform.localEulerAngles.x, waypoints[target_waypoint_run].localEulerAngles.x, Time.deltaTime);
        anglePosy = Mathf.LerpAngle(transform.localEulerAngles.y, waypoints[target_waypoint_run].localEulerAngles.y, Time.deltaTime);
        anglePosz = Mathf.LerpAngle(transform.localEulerAngles.z, waypoints[target_waypoint_run].localEulerAngles.z, Time.deltaTime);
        transform.localEulerAngles = new Vector3(anglePosx, anglePosy, anglePosz);

    }
    private void MoveCameraToWaypoint(int targetWaypointIndex)
    {
        transform.position = Vector3.Lerp(transform.position, waypoints[targetWaypointIndex].position, Time.deltaTime);
    }

    int GetWaypointTarget(int nomor_soal)
    {
        if (target_waypoint.ContainsKey(nomor_soal))
        {
            return target_waypoint[nomor_soal];
        }
        return waypoints.Length;
    }

    public void ButtonCameraPositionValue(int nomor)
    {
        Script_Component_Identification3.ID_OnSelect_Prev = nomor;
    }
}
