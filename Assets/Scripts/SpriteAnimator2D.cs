using System;
using UnityEngine;

[System.Serializable]
public class AnimationClip2D
{
    public string name;
    public Sprite[] frames;
    public float frameRate = 12f;
    public bool loop = true;
}

public class SpriteAnimator2D : MonoBehaviour
{
    public event Action OnAnimationFinished;
    public SpriteRenderer spriteRenderer;
    public AnimationClip2D[] clips;

    private AnimationClip2D currentClip;
    private int frameIndex;
    private float timer;
    public bool isFrozen = false;

    void Update()
    {
        if (currentClip == null || isFrozen) return;

        timer += Time.deltaTime;

        if (timer >= 1f / currentClip.frameRate)
        {
            timer = 0f;
            frameIndex++;

            if (frameIndex >= currentClip.frames.Length)
            {
                if (currentClip.loop)
                    frameIndex = 0;
                else {
                    frameIndex = currentClip.frames.Length - 1;
                }
            }

            spriteRenderer.sprite = currentClip.frames[frameIndex];
        }
    }

    public void Play(string clipName)
    {
        if (currentClip != null && currentClip.name == clipName)
            return;

        currentClip = System.Array.Find(clips, c => c.name == clipName);

        frameIndex = 0;
        timer = 0f;

        if (currentClip != null && currentClip.frames.Length > 0) {
            spriteRenderer.sprite = currentClip.frames[0];
        }        
    }

    public void SetFrameRate(float newRate)
    {
        if (currentClip != null)
            currentClip.frameRate = newRate;
    }
}