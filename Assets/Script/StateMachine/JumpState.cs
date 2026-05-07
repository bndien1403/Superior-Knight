using UnityEngine;

public class JumpState : AbstractState
{
    public override int Priority => 10;

    private float _timeInAir;
    private const float GroundCheckDelay = 0.2f;

    public JumpState(PlayerController controller) : base(controller) { }

    public override bool ReadyToRun()
    {
        if (!Actions.jump) return false;

        // Nhảy từ mặt đất
        if (Controller.IsGrounded()) return true;

        // Double jump — đang trên không và còn lượt nhảy
        if (!Controller.IsGrounded() && Controller.JumpCount < Controller.maxJumpCount)
            return true;

        return false;
    }

    public override void OnEnter()
    {
        _timeInAir = 0f;
        IsRunning  = true;

        Controller.JumpCount++;

        // Reset velocity Y trước khi nhảy → double jump không bị cộng dồn
        Vector3 vel = Controller.Rigidbody.linearVelocity;
        vel.y = 0f;
        Controller.Rigidbody.linearVelocity = vel;
        Controller.Rigidbody.AddForce(Vector3.up * Controller.jumpForce, ForceMode.Impulse);

        PlayAnimation("JumpFull_Normal_RM_SwordAndShield", 0.15f);
    }

    public override void OnUpdate()
    {
        _timeInAir += Time.deltaTime;

        // Double jump — bấm Space lần 2 khi đang trên không
        if (Actions.jump 
            && !Controller.IsGrounded() 
            && Controller.JumpCount < Controller.maxJumpCount)
        {
            Controller.JumpCount++;

            Vector3 vel = Controller.Rigidbody.linearVelocity;
            vel.y = 0f;
            Controller.Rigidbody.linearVelocity = vel;
            Controller.Rigidbody.AddForce(Vector3.up * Controller.jumpForce, ForceMode.Impulse);

            PlayAnimation("JumpFull_Spin_RM_SwordAndShield", 0.15f);

            _timeInAir = 0f;  // Reset delay để không thoát state ngay
        }

        if (_timeInAir < GroundCheckDelay) return;

        if (Controller.IsGrounded() && Controller.GetVelocityY() <= 0f)
            IsRunning = false;
    }

    public override void OnExit()
    {
        IsRunning = false;

        // Reset jump count khi chạm đất thật sự
        if (Controller.IsGrounded())
            Controller.JumpCount = 0;
    }
}