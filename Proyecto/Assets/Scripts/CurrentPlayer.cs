using System.Collections.Generic;

public static class CurrentPlayer
{
    public static int id;
    public static string username;
    public static string email;

    public static List<int> unlockedCharacters = new List<int>();
    public static List<int> unlockedAchievements = new List<int>();
    public static int highestScore = 0;
}
