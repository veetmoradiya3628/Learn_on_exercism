static class SavingsAccount
{
    public static float InterestRate(decimal balance)
    {
        float ans = 0f;
        if(balance < 0) {
            ans = 3.213f;
        } else if(balance < 1000) {
            ans = 0.5f;
        } else if(balance >= 1000 && balance < 5000) {
            ans = 1.621f;
        } else if(balance >= 5000) {
            ans = 2.475f;
        }
        return ans;
    }

    public static decimal Interest(decimal balance)
    {
        return balance * (decimal)InterestRate(balance) / 100.0m;
    }

    public static decimal AnnualBalanceUpdate(decimal balance)
    {
        return balance + Interest(balance);
    }

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        int years = 0;
        while (balance < targetBalance)
        {
            balance = AnnualBalanceUpdate(balance);
            years++;
        }
        return years;
    }
}
