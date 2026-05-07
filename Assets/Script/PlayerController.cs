using System;
using UnityEngine;

[RequireComponent(typeof(StateManager))]
public class PlayerController : MonoBehaviour
{
public Animator Animator { get; private set; }
public Rigidbody Rigidbody { get; private set; }
public StateManager StateManager { get; private set; }
public CharacterAction Actions { get; private set; }


[SerializeField] public float speed     = 5f;
[SerializeField] public float jumpForce = 7f;
[SerializeField] public int maxJumpCount = 2;
[SerializeField] private LayerMask _groundLayer;
public int JumpCount { get; set; }

private void Awake()
{
    Animator = GetComponent<Animator>();
    Rigidbody = GetComponent<Rigidbody>();
    StateManager = GetComponent<StateManager>();
    Actions      = new CharacterAction();
}

void Start()
{
    Physics.gravity *= 1.5f;
    StateManager.RegisterState(new IdleState(this));
    StateManager.RegisterState(new MovingState(this));
    StateManager.RegisterState(new JumpState(this));
}

void Update()
{
    Actions.move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    Actions.jump = Input.GetKeyDown(KeyCode.Space);
}

public bool IsGrounded()
{
    Vector3 origin = transform.position + Vector3.up * 0.1f;
    return Physics.Raycast(origin, Vector3.down, 0.3f, _groundLayer);
}

public float GetVelocityY() => Rigidbody.linearVelocity.y;
void LateUpdate()
{
    Actions.jump   = false;
    Actions.attack = false;
    Actions.dodge  = false;
}
}
