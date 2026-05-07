using UnityEngine;

public class IdleState : AbstractState
{
    public override int Priority => 0;

    public IdleState(PlayerController controller) : base(controller) { }

    public override bool ReadyToRun()
    {
        return Controller.IsGrounded() 
               && !Actions.IsMoving 
               && !Actions.jump;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        PlayAnimation("Idle_Battle_SwordAndShield", 0.2f);

        // Dừng hẳn khi vào Idle
        Vector3 vel = Controller.Rigidbody.linearVelocity;
        vel.x = 0f;
        vel.z = 0f;
        Controller.Rigidbody.linearVelocity = vel;
    }

    public override void OnUpdate() { }

    public override void OnExit()
    {
        base.OnExit();
    }
}