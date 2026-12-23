class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return new int[]{0, 2, 5, 3, 7, 8, 4};
    }

    public int Today()
    {
        return birdsPerDay[birdsPerDay.Length - 1];
    }

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Length - 1] += 1;
    }

    public bool HasDayWithoutBirds()
    {
        foreach (var bird in birdsPerDay)
        {
            if(bird == 0) {
                return true;
            }
        }
        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int total = 0;
        for(var i = 0; i < numberOfDays; i++) {
            total += birdsPerDay[i];
        }
        return total;
    }

    public int BusyDays()
    {
        int total = 0;
        for(var i = 0; i < birdsPerDay.Length; i++) {
            if(birdsPerDay[i] >= 5){
                total++;
            }
        }
        return total;
    }
}
