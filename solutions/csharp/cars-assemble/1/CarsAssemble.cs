static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        double ans = 0;
        if(speed >= 1 && speed <= 4) {
            ans = 1;
        } else if(speed >= 5 && speed <= 8) {
            ans = 0.9;
        } else if(speed == 9) {
            ans = 0.8;
        } else if(speed == 10){
            ans = 0.77;
        }
        return ans;
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        return 221 * speed * SuccessRate(speed);
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        return (int)(ProductionRatePerHour(speed) / 60);
    }
}
