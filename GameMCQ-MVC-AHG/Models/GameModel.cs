namespace HospitalMS_Demo.Models
{
    public class GameModel
    {
        public static List<int> Leaderboard = new List<int>();

        // Method to save points
        public static void SavePoints(int points)
        {
            Leaderboard.Add(points);
        }

        // Method to get leaderboard (sorted descending)
        public static List<int> GetLeaderboard()
        {
            return Leaderboard.OrderByDescending(x => x).ToList();
        }

        // Method to reset leaderboard (if necessary)
        public static void ResetLeaderboard()
        {
            Leaderboard.Clear();
        }
    }
}
