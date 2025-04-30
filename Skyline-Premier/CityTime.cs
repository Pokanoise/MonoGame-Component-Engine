using System;

internal class CityTime
{
    private float timeMultiplier; // Controls the speed of in-game time
    private float elapsedRealTime; // Tracks elapsed real-world time
    public int Hours { get; private set; } // Tracks in-game hours
    public int Days { get; private set; } // Tracks in-game days
    public int Weeks { get; private set; } // Tracks in-game weeks

    private const int HoursPerDay = 24;
    private const int DaysPerWeek = 7;

    public CityTime()
    {
        this.timeMultiplier = 6000f; 
        this.elapsedRealTime = 0.0f;
        this.Hours = 0;
        this.Days = 0;
        this.Weeks = 0;
    }

    public void Update(float realTimeDelta)
    {
        float scaledTimeDelta = realTimeDelta * timeMultiplier;
        elapsedRealTime += scaledTimeDelta;

        while (elapsedRealTime >= 3600) // 3600 seconds = 1 in-game hour
        {
            elapsedRealTime -= 3600; // Subtract 1 hour worth of seconds
            Hours++;

            if (Hours >= HoursPerDay)
            {
                Hours = 0;
                Days++;

                if (Days >= DaysPerWeek)
                {
                    Days = 0;
                    Weeks++;
                }
            }
        }
    }

    /// <summary>
    /// Returns the current hour in 12-hour format.
    /// </summary>
    public int GetHour()
    {
        int hour12 = Hours % 12;
        return hour12 == 0 ? 12 : hour12; // Handle 12 AM/PM case
    }

    /// <summary>
    /// Returns "AM" or "PM" depending on the current in-game hour.
    /// </summary>
    public string GetAMPM()
    {
        return Hours >= 12 ? "PM" : "AM";
    }

    /// <summary>
    /// Getter for in-game day
    /// </summary>
    public int GetDay()
    {
        return Days;
    }

    /// <summary>
    /// Getter for in-game week
    /// </summary>
    public int GetWeek()
    {
        return Weeks;
    }

    public string GetFormattedTime()
    {
        return $"{Weeks} weeks, {Days} days, {GetHour():D2}:{GetAMPM()}";
    }

    public void ResetTime()
    {
        elapsedRealTime = 0.0f;
        Hours = 0;
        Days = 0;
        Weeks = 0;
    }
}
