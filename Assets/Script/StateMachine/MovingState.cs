using UnityEngine ;
public class MovingState : AbstractState
{
    public override int Priority => 1;

    public MovingState(PlayerController controller) : base(controller) { }

    public override bool ReadyToRun()
    {
        return Controller.IsGrounded() && Actions.IsMoving && !Actions.jump;
    }

    public override void OnEnter()
    {
        IsRunning = true;
        PlayAnimation("MoveFWD_Normal_InPlace_SwordAndShield", 0.2f);
    }

    public override void OnUpdate()
    {
        // Tự cập nhật IsRunning — không chờ OnExit
        IsRunning = Actions.IsMoving && Controller.IsGrounded();

        if (!Actions.IsMoving)
        {
            StopMovement();
            return;
        }

        Vector3 direction = GetMovementDirection().normalized;
        RotateToMovement(15f);

        float speedMult = Input.GetKey(KeyCode.LeftShift) ? 2f : 1f;

        /*Vector3 vel = Controller.Rigidbody.linearVelocity;
        vel.x = direction.x * Controller.speed * speedMult;
        vel.z = direction.z * Controller.speed * speedMult;
        Controller.Rigidbody.linearVelocity = vel;*/
        // Thêm tạm vào OnUpdate để test
        Controller.transform.position += direction * Controller.speed*speedMult * Time.deltaTime;
       // Debug.Log($"direction: {direction} | vel: {vel} | speed: {Controller.speed}");
    }

    public override void OnExit()
    {
        IsRunning = false;
        StopMovement();
    }

    private void StopMovement()
    {
        Vector3 vel = Controller.Rigidbody.linearVelocity;
        vel.x = 0f;
        vel.z = 0f;
        Controller.Rigidbody.linearVelocity = vel;
    }
}