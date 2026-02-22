using UnityEngine;

public enum MarioState
{
    Small,
    Large,
    Flower,
    Invincible
}

public class State : MonoBehaviour
{
    public MarioState currentState = MarioState.Small;
    public MarioState previousState = MarioState.Small;

    public void Grow()
    {
        previousState = currentState;
        currentState = MarioState.Large;
    }

    public void Shrink()
    {
        previousState = currentState;
        currentState = MarioState.Small;
    }

    public void Flower()
    {
        previousState = currentState;
        currentState = MarioState.Flower;
    }

    public void Invincible()
    {
        previousState = currentState;
        currentState = MarioState.Invincible;
    }

    public void SetState(MarioState newState)
    {
        currentState = newState;
        previousState = newState;
    }
}
