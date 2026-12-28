public class Utils
{
    public static bool IsVersionCorrect(string Version)
    {
        string[] nums = Version.Split(".");

        if (nums.Length != 3) return false;

        foreach (string num in nums)
        {
            if ((num.Length > 1 && num[0] == '0') || num == "-0") return false;
            if (!int.TryParse(num, out int parsedNum) || parsedNum < 0) return false;

        }
        return true;
    }

    public static bool CanChangeReleaseStatus(ReleaseStatus? oldStatus, ReleaseStatus? newStatus)
    // same status -> error
    // step back -> error
    // 2 or more steps -> error
    {
        if (newStatus is null || oldStatus is null) return false;

        if (newStatus.Value - oldStatus.Value == 1 && newStatus <= ReleaseStatus.Released) return true;
        return false;
    }
}