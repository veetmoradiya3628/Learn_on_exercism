public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        bool IsNewYork = phoneNumber.Substring(0, 3).Trim() == "212";
        bool IsFake = phoneNumber.Substring(4, 6).StartsWith("555");
        string LocalNumber = phoneNumber.Substring(8).Trim();
        return (IsNewYork, IsFake, LocalNumber);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.Item2;
    }
}
