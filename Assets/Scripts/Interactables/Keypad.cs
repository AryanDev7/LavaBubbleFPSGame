using UnityEngine;

public class Keypad : Interactable
{
    Animator animator;
    private string startPrompt;
    private bool rotationState;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {

    }

    protected override void Interact()
    {
        rotationState = !rotationState;
        animator.SetBool("isRotated", rotationState);
    }
}
