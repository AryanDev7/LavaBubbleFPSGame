using UnityEngine;
using System.Collections.Generic;

public abstract class Interactable : MonoBehaviour
{

    public bool useEvents;
    [Header("Interactable")]
    public string promptMessage; // Message displayed to player

    [Header("Outline (auto)")]
    [Tooltip("Material used to render the outline mesh (should use Cull = Front)")]
    public Material outlineMaterial;
    [Tooltip("Scale applied to outline mesh relative to the original mesh")]
    public float outlineScale = 1.04f;

    // created outline objects (one per MeshFilter)
    private List<GameObject> _outlineCopies = new List<GameObject>();

    // called from player script
    public void baseInteract()
    {
        if (useEvents)
        {
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        }
        Interact();
    }

    // template method for subclasses
    protected virtual void Interact()
    {
        
    }

    // Build outline copies for every MeshFilter child — called automatically at Awake
    protected virtual void Awake()
    {
        if (outlineMaterial == null) return;
        CreateOutlineCopies();
        SetOutlineActive(false);
    }

    private void CreateOutlineCopies()
    {
        // remove previous if any
        foreach (var o in _outlineCopies) if (o != null) Destroy(o);
        _outlineCopies.Clear();

        MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(includeInactive: true);
        foreach (MeshFilter mf in filters)
        {
            if (mf.sharedMesh == null) continue;

            // create a child go under the original mesh transform so local transform matches
            GameObject copy = new GameObject("_outline_" + mf.gameObject.name);
            copy.transform.SetParent(mf.transform, false); // local alignment

            // add filter & renderer
            MeshFilter newMF = copy.AddComponent<MeshFilter>();
            newMF.sharedMesh = mf.sharedMesh;

            MeshRenderer newMR = copy.AddComponent<MeshRenderer>();
            newMR.sharedMaterial = outlineMaterial;

            // disable shadows / light receive to keep it clean
            newMR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            newMR.receiveShadows = false;

            // scale slightly so rim appears
            copy.transform.localScale = Vector3.one * outlineScale;

            // ensure not editable in hierarchy accidentally
            copy.hideFlags = HideFlags.DontSaveInEditor;

            _outlineCopies.Add(copy);
        }
    }

    // enable/disable outline copies
    public void SetOutlineActive(bool on)
    {
        for (int i = 0; i < _outlineCopies.Count; i++)
        {
            if (_outlineCopies[i] != null)
                _outlineCopies[i].SetActive(on);
        }
    }

    // safe cleanup
    protected virtual void OnDestroy()
    {
        foreach (var o in _outlineCopies) if (o != null) Destroy(o);
        _outlineCopies.Clear();
    }
}
