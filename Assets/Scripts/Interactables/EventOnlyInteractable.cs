using UnityEngine;

public class EventOnlyInteractable : Interactable
{
    protected override void Awake()
    {
        // If outlineMaterial not set manually in Inspector, load default
        if (outlineMaterial == null)
        {
            // Looks for Assets/Materials/OutlineMaterial.mat (case-sensitive!)
            outlineMaterial = Resources.Load<Material>("Materials/OutlineMaterial");
        }

        base.Awake();
    }
}
