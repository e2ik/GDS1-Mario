using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class MarioColorChange : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _layer1;
    [SerializeField] private SpriteRenderer _layer2;
    [SerializeField] private SpriteRenderer _layer3;

    [SerializeField] private Color _defaultColor1;
    [SerializeField] private Color _defaultColor2;
    [SerializeField] private Color _defaultColor3;

    [SerializeField] private Color _flowerColor1;
    [SerializeField] private Color _flowerColor2;
    [SerializeField] private Color _flowerColor3;

    // Invincibility Colours
    [SerializeField] private Color _invincibleColor1_frame1;
    [SerializeField] private Color _invincibleColor2_frame1;
    [SerializeField] private Color _invincibleColor3_frame1;

    [SerializeField] private Color _invincibleColor1_frame2;
    [SerializeField] private Color _invincibleColor2_frame2;
    [SerializeField] private Color _invincibleColor3_frame2;

    [SerializeField] private Color _invincibleColor1_frame3;
    [SerializeField] private Color _invincibleColor2_frame3;
    [SerializeField] private Color _invincibleColor3_frame3;


    [SerializeField] private float _flashInterval = 0.1f;
    [SerializeField] private float _invincibleTime = 3f;
    [SerializeField] private float _transformTime = 0.3f;
    [SerializeField] private float _transformInterval = 0.05f;

    private Coroutine _starRoutine;
    private State _state;
    private MarioMovement _mM;

    public SpriteAnimator2D[] _anims;
    public Timer _timer;
    
    public void ChangeColor(Color color1, Color color2, Color color3)
    {
        _layer1.color = color1;
        _layer2.color = color2;
        _layer3.color = color3;
    }

    void Start()
    {
        _defaultColor1 = _layer1.color;
        _defaultColor2 = _layer2.color;
        _defaultColor3 = _layer3.color;
        _state = GetComponent<State>();
        _mM = GetComponent<MarioMovement>();
    }

    public void OnCollectStar()
    {
        if (_starRoutine != null)
        {
            StopCoroutine(_starRoutine);
        }
        _starRoutine = StartCoroutine(Invincibility());
    }

    IEnumerator Invincibility()
    {
        _state.previousState = _state.currentState;
        _state.Invincible();
        
        float timer = 0f;
        int frame = 0;

        Color[] frame1 = { _invincibleColor1_frame1, _invincibleColor2_frame1, _invincibleColor3_frame1 };
        Color[] frame2 = { _invincibleColor1_frame2, _invincibleColor2_frame2, _invincibleColor3_frame2 };
        Color[] frame3 = { _invincibleColor1_frame3, _invincibleColor2_frame3, _invincibleColor3_frame3 };

        Color[][] frames = { frame1, frame2, frame3 };

        while (timer < _invincibleTime)
        {
            ChangeColor(frames[frame][0], frames[frame][1], frames[frame][2]);
            frame = (frame + 1) % frames.Length;

            yield return new WaitForSeconds(_flashInterval);
            timer += _flashInterval;
        }
        _state.currentState = _state.previousState;
        if (_state.currentState == MarioState.Small || _state.currentState == MarioState.Large)
            ChangeColor(_defaultColor1, _defaultColor2, _defaultColor3);
        if (_state.currentState == MarioState.Flower)
            ChangeColor(_flowerColor1, _flowerColor2, _flowerColor3);
    }

    IEnumerator FlowerTranform()
    {
        _timer.freezeCount = true;
        foreach (SpriteAnimator2D anim in _anims) anim.isFrozen = true;
        _mM.canMove = false;
        float timer = 0f;
        int frame = 0;

        Color[] frame1 = { _defaultColor1, _defaultColor2, _defaultColor3 };
        Color[] frame2 = { _flowerColor1, _defaultColor2, _defaultColor3 };
        Color[] frame3 = { _invincibleColor1_frame2, _invincibleColor2_frame2, _invincibleColor3_frame2 };

        Color[][] frames = { frame1, frame2, frame3 };

        while (timer < _transformTime)
        {
            ChangeColor(frames[frame][0], frames[frame][1], frames[frame][2]);
            frame = (frame + 1) % frames.Length;

            yield return new WaitForSeconds(_transformInterval);
            timer += _transformInterval;
        }
        ChangeColor(_flowerColor1, _flowerColor2, _flowerColor3);
        _mM.canMove = true;
        foreach (SpriteAnimator2D anim in _anims) anim.isFrozen = false;
        _timer.freezeCount = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);
        if (other.gameObject.name == "Star")
        {
            Destroy(other.gameObject);
            OnCollectStar();
        }

        if (other.gameObject.name == "Mushroom")
        {
            _state.Grow();
            Destroy(other.gameObject);
            _state.previousState = MarioState.Small;
        }

        if (other.gameObject.name == "Flower")
        {
            _state.Flower();
            StartCoroutine(FlowerTranform());
            Destroy(other.gameObject);
            _state.previousState = MarioState.Large;
        }
    }
}
