class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

    public int RemainingMinutesInOven(int timePassed)
    {
        return ExpectedMinutesInOven() - timePassed;
    }

    public int PreparationTimeInMinutes(int noOfLasagna)
    {
        return 2 * noOfLasagna;
    }

    public int ElapsedTimeInMinutes(int noOfLasagna, int timePassed)
    {
        return PreparationTimeInMinutes(noOfLasagna) + timePassed;
    }
}