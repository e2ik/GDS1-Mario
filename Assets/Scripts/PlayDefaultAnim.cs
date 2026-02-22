using UnityEngine;

public class PlayDefaultAnim : MonoBehaviour
{
    SpriteAnimator2D _anim;

    void Start()
    {
        _anim = GetComponent<SpriteAnimator2D>();
        _anim.Play("Default");
    }
}
