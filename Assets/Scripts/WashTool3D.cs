using UnityEngine;
using UnityEngine.EventSystems;

public class WashTool3D : MonoBehaviour
{
    [Header("Tool settings")]
    public float toolPower = 1f; // base power of the tool (upgradable)
    public ParticleSystem splashPrefab;
    public AudioClip splashClip;
    public float splashSoundVolume = 0.7f;

    Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        // Touch input
        if (Input.touchSupported && Input.touchCount > 0)
        {
            foreach (Touch t in Input.touches)
            {
                if (t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    HandlePointer(t.position);
                }
            }
        }
        else
        {
            // Mouse fallback for editor
            if (Input.GetMouseButton(0))
            {
                HandlePointer(Input.mousePosition);
            }
        }
    }

    void HandlePointer(Vector2 screenPos)
    {
        // Avoid interacting through UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Ray ray = mainCam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            CarDirt3D car = hit.collider.GetComponentInParent<CarDirt3D>();
            if (car != null)
            {
                car.ApplyWash(toolPower, GameManager.Instance.washEfficiencyMultiplier, Time.deltaTime);

                // Spawn particle at hit point
                if (splashPrefab)
                {
                    ParticleSystem splash = Instantiate(splashPrefab, hit.point + hit.normal * 0.01f, Quaternion.LookRotation(hit.normal));
                    splash.transform.SetParent(car.transform);
                    splash.Play();
                    Destroy(splash.gameObject, 3f);
                }

                // Play sound
                if (splashClip && AudioManager.Instance != null)
                    AudioManager.Instance.PlayOneShot(splashClip, splashSoundVolume);
            }
        }
    }
}
