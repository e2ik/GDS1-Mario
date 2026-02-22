using UnityEngine;

public class mushroom : MonoBehaviour
{
    [SerializeField] private State _marioState;
    [SerializeField] private Sprite _mushroom;
    [SerializeField] private Sprite _flower;

    private SpriteRenderer _sr;

    void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (_marioState.currentState == MarioState.Small)
        {
            _sr.sprite = _mushroom;
            gameObject.name = "Mushroom";
        }
        else if (_marioState.currentState == MarioState.Large || _marioState.currentState == MarioState.Flower)
        {
            _sr.sprite = _flower;
            gameObject.name = "Flower";
        }
    }
}
