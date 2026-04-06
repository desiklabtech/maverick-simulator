using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshIdentifier : MonoBehaviour
{
    public GameObject objek_referensi;
    public GameObject objek_asli;

    public MeshFilter[] mesh_objek_asli;
    public MeshFilter[] mesh_objek_referensi;
    // Start is called before the first frame update
    void OnValidate()
    {

        mesh_objek_referensi = objek_referensi.GetComponentsInChildren<MeshFilter>();
        mesh_objek_asli = objek_asli.GetComponentsInChildren<MeshFilter>();

        for (int i = 0; i < mesh_objek_referensi.Length; i++)
        {
            for (int j = 0; j < mesh_objek_asli.Length; j++)
            {
                if (mesh_objek_asli[j].name == mesh_objek_referensi[i].name)
                {
                    mesh_objek_asli[j].sharedMesh = mesh_objek_referensi[i].sharedMesh;
                }
            }
        }
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
