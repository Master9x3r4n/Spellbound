using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class FloorLayout : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material primaryMaterial;
    [SerializeField] private Material secondaryMaterial;
    [SerializeField] private bool toggleGrid;

    private MeshRenderer meshRenderer;

    private void OnValidate()
    {
        // OnValidate runs inside the Editor whenever a inspector value changes
        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        ApplyCurrentMaterial();
    }

    private void ApplyCurrentMaterial()
    {
        if (meshRenderer == null) return;

        Material targetMaterial = toggleGrid ? secondaryMaterial : primaryMaterial;

        if (targetMaterial != null)
        {
            meshRenderer.sharedMaterial = targetMaterial;
        }
    }
}