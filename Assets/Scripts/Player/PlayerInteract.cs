using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;
    [SerializeField] private float distance = 3f;
    [SerializeField] private LayerMask mask;
    private InputManager inputManager;

    private Interactable currentTarget;

    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
        inputManager = GetComponent<InputManager>();
    }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) 
        return;

        // ray from camera center
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance, Color.cyan);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, distance, mask))
        {
            Interactable interactable = hitInfo.collider.GetComponentInParent<Interactable>();
            if (interactable != null)
            {
                // new target
                if (currentTarget != interactable)
                {
                    ClearCurrentTarget();
                    currentTarget = interactable;
                    currentTarget.SetOutlineActive(true);
                }

                // Display prompt (or use UI manager)
                Debug.Log(currentTarget.promptMessage);

                if (inputManager.OnFoot.Interact.triggered)
                {
                    interactable.baseInteract();
                }
            }
            else
            {
                ClearCurrentTarget();
            }
        }
        else
        {
            ClearCurrentTarget();
        }
    }

    private void ClearCurrentTarget()
    {
        if (currentTarget != null)
        {
            currentTarget.SetOutlineActive(false);
            currentTarget = null;
        }
    }

    private void OnDisable()
    {
        ClearCurrentTarget();
    }
}
