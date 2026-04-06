using UnityEngine;

public class HoverOverlay : MonoBehaviour
{
    private MeshRenderer[] renderers;
    private Material[][] originalMaterials;
    public Material overlayMaterial;

    void Awake()
    {
        // Load dari Resources

        renderers = GetComponentsInChildren<MeshRenderer>();
        originalMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;
        }
    }

    public void OnHoverEnter()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] newMats = new Material[originalMaterials[i].Length + 1];
            originalMaterials[i].CopyTo(newMats, 0);
            newMats[newMats.Length - 1] = overlayMaterial;

            renderers[i].sharedMaterials = newMats;
        }
    }

    public void OnHoverExit()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sharedMaterials = originalMaterials[i];
        }
    }
}