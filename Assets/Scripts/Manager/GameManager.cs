using UnityEngine;
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Placement,
        Wave
    }
    public GameState currentState = GameState.Placement;
}
