using UnityEngine;

public class CharacterAction
{
    public Vector2 move = Vector2.zero;

    public bool jump = false;
    public bool attack = false;
    public bool dodge = false;

    public bool IsMoving => move != Vector2.zero;
}
