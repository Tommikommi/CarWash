using UnityEngine;
using System;

[RequireComponent(typeof(Collider))]
public class CarDirt3D : MonoBehaviour
{
    [Range(0f,1f)]
    public float dirt = 1f; // 1 = fully dirty, 0 = clean
    public float baseCleanRate = 0.6f; // dirt reduced per second at toolPower=1

    [Header("Dirt Visuals")]
    // This should be a Renderer (a decal quad or child mesh) whose material has a color/alpha we can change
    public Renderer dirtRenderer;
    public string dirtColorProperty = "_Color"; // property name in material

    public event Action OnCarFullyCleaned;

    void Start()
    {
        UpdateVisual();
    }

    public void ApplyWash(float toolPower, float multiplier, float deltaTime)
    {
        if (dirt <= 0f) return;
        float reduction = toolPower * baseCleanRate * multiplier * deltaTime;
        dirt = Mathf.Max(0f, dirt - reduction);
        UpdateVisual();
        if (dirt <= 0f)
        {
            dirt = 0f;
            OnCarFullyCleaned?.Invoke();
        }
    }

    void UpdateVisual()
    {
        if (dirtRenderer != null)
        {
            Material mat = dirtRenderer.material;
            if (mat != null && mat.HasProperty(dirtColorProperty))
            {
                Color c = mat.GetColor(dirtColorProperty);
                // map dirt (1..0) to alpha (0.95 .. 0)
                c.a = Mathf.Clamp01(dirt) * 0.95f;
                mat.SetColor(dirtColorProperty, c);
            }
        }
    }

    public float GetDirtPercent() => dirt;
}
