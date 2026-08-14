using UnityEngine;

public class ParticleTrigger : MonoBehaviour
{
    public ParticleSystem particlePrefab;

    public void PlayAt(Vector3 worldPos, Transform parent = null)
    {
        if (particlePrefab == null) return;
        var inst = Instantiate(particlePrefab, worldPos, Quaternion.identity);
        if (parent != null) inst.transform.parent = parent;
        inst.Play();
        Destroy(inst.gameObject, 3f);
    }
}
