// AbstractState — bỏ duplicate, lấy từ Controller thay vì GetComponent

using UnityEngine;

public abstract class AbstractState : IState
{
    protected readonly PlayerController Controller;
    protected readonly CharacterAction Actions;
    protected readonly Animator Animator;

    public virtual int Priority    => 0;
    public bool IsRunning { get; protected set; }

    protected AbstractState(PlayerController controller)
    {
        Controller = controller;
        Actions    = controller.Actions;    // Lấy từ cache
        Animator   = controller.Animator;   // Lấy từ cache
    }

    public abstract bool ReadyToRun();
    public abstract void OnUpdate();

    public virtual void OnEnter() { IsRunning = true;  }
    public virtual void OnExit()  { IsRunning = false; }

    protected void PlayAnimation(string anim, float crossFade = 0.3f)
    {
        Animator.CrossFade(anim, crossFade);
    }

    protected Vector3 GetMovementDirection()
    {
        Transform cam = Camera.main.transform;

        Vector3 camForward = cam.forward; camForward.y = 0f; camForward.Normalize();
        Vector3 camRight   = cam.right;   camRight.y   = 0f; camRight.Normalize();

        return camForward * Actions.move.y + camRight * Actions.move.x;
    }

    protected void RotateToMovement(float speed)
    {
        Vector3 dir = GetMovementDirection();
        if (dir.sqrMagnitude == 0f) return;

        Quaternion target = Quaternion.LookRotation(dir);
        Controller.transform.rotation = Quaternion.Slerp(
            Controller.transform.rotation, target, speed * Time.deltaTime
        );
    }
}