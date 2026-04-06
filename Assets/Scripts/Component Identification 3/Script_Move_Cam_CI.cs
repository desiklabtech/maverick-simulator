using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_Move_Cam_CI : MonoBehaviour
{
    Vector3 waypoint_default;
    public Transform[] waypoints; // Array of waypoints for the camera to follow.
    public float moveSpeed = 2f; // Speed of camera movement.
    public int[] destination; // Speed of camera movement.
    [SerializeField] private int currentWaypointIndex = 0; // Index of the current waypoint.
    public Dictionary<int, int> target_waypoint = new Dictionary<int, int>();
    public float min_x, max_x, min_y, max_y, min_z, max_z;
    float toleransi;

    private void Start()
    {
        toleransi = 0.1f;

        waypoint_default = gameObject.transform.position;
        for (int i = 0; i < destination.Length; i++)
        {
            target_waypoint.Add(i, destination[i]);
        }

        
    }

    void Update()
    {

        if (Script_Component_Identification3.ID_OnSelect_Prev != -1)
        {
            int target_waypoint_run = GetWaypointTarget(Script_Component_Identification3.ID_OnSelect_Prev);
            MoveCameraToWaypoint(target_waypoint_run);
            (min_x, max_x, min_y, max_y, min_z, max_z) = GetMinMaxToleransi(toleransi, waypoints[target_waypoint_run].position);

            if (gameObject.transform.position.x > min_x && gameObject.transform.position.x < max_x && gameObject.transform.position.y < max_y && gameObject.transform.position.y > min_y && gameObject.transform.position.z > min_z && gameObject.transform.position.z < max_z)
            {
                Script_Component_Identification3.nearPosition = true;
            }
            else
            {
                Script_Component_Identification3.nearPosition = false;
            }
            Debug.Log(Script_Component_Identification3.nearPosition);
            var anglePosx = transform.localEulerAngles.x;
            var anglePosy = transform.localEulerAngles.y;
            var anglePosz = transform.localEulerAngles.z;
            anglePosx = Mathf.LerpAngle(transform.localEulerAngles.x, waypoints[target_waypoint_run].localEulerAngles.x, Time.deltaTime);
            anglePosy = Mathf.LerpAngle(transform.localEulerAngles.y, waypoints[target_waypoint_run].localEulerAngles.y, Time.deltaTime);
            anglePosz = Mathf.LerpAngle(transform.localEulerAngles.z, waypoints[target_waypoint_run].localEulerAngles.z, Time.deltaTime);
            transform.localEulerAngles = new Vector3(anglePosx, anglePosy, anglePosz);
        }
        else
        {
            Debug.Log("test");
            transform.position = Vector3.Lerp(transform.position, waypoint_default, Time.deltaTime);
            transform.localEulerAngles = new Vector3(0, 0, 0);
        }


    }
    private void MoveCameraToWaypoint(int targetWaypointIndex)
    {    
        transform.position = Vector3.Lerp(transform.position, waypoints[targetWaypointIndex].position, Time.deltaTime);
    }
    (float, float, float, float, float, float) GetMinMaxToleransi(float toleransi, Vector3 pos_cam_now)
    {
        return (pos_cam_now.x - toleransi, pos_cam_now.x + toleransi, pos_cam_now.y - toleransi, pos_cam_now.y + toleransi, pos_cam_now.z - toleransi, pos_cam_now.z + toleransi);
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
