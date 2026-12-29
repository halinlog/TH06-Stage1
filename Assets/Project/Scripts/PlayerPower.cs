using UnityEngine;

public class PlayerPower : MonoBehaviour
{
    [SerializeField] private int powerLevel = 1;
    [SerializeField] private int power = 0;

    public int PowerLevel => powerLevel;

    private const int maxPower = 128;
    private const int maxLevel = 9;

    public int calcLevel()
    {
        if(power >= 0 && power <= 7)
            powerLevel = 1;
        else if(power >= 8 && power <= 15)
            powerLevel = 2;
        else if (power >= 16 && power <= 31)
            powerLevel = 3;
        else if (power >= 32 && power <= 47)
            powerLevel = 4;
        else if (power >= 48 && power <= 63)
            powerLevel = 5;
        else if (power >= 64 && power <= 79)
            powerLevel = 6;
        else if (power >= 80 && power <= 95)
            powerLevel = 7;
        else if (power >= 96 && power <= 127)
            powerLevel = 8;
        else if (power >= maxPower)
            powerLevel = maxLevel;
        return powerLevel;
    }

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        calcLevel();
    }
}
