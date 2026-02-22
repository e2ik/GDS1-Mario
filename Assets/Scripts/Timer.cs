using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public int timer = 400;
    private int timeLeft;

    public Image timer1;
    public Image timer2;
    public Image timer3;
    public bool freezeCount = false;

    public Sprite[] numbers = new Sprite[10];

    [SerializeField] private float tickInterval = 0.4f;
    private float timerAccumulator = 0f;

    void Start()
    {
        timeLeft = timer;
        UpdateUI();
    }

    void Update()
    {
        if (freezeCount)
            return;
        timerAccumulator += Time.deltaTime;

        while (timerAccumulator >= tickInterval)
        {
            timerAccumulator -= tickInterval;
            Tick();
        }
    }

    void Tick()
    {
        timeLeft--;
        UpdateUI();
    }

    void UpdateUI()
    {
        int hundreds = timeLeft / 100;
        int tens = (timeLeft % 100) / 10;
        int ones = timeLeft % 10;

        timer1.sprite = numbers[hundreds];
        timer2.sprite = numbers[tens];
        timer3.sprite = numbers[ones];
    }


}
