namespace HospitalMS_Demo.Models
{
    public class GameModel
    {
        // public static List<int> Leaderboard = new List<int>();

        // // Method to save points
        // public static void SavePoints(int points)
        // {
        //     Leaderboard.Add(points);
        // }

        // // Method to get leaderboard (sorted descending)
        // public static List<int> GetLeaderboard()
        // {
        //     return Leaderboard.OrderByDescending(x => x).ToList();
        // }

        // // Method to reset leaderboard (if necessary)
        // public static void ResetLeaderboard()
        // {
        //     Leaderboard.Clear();
        // }


        // Dictionary to hold team names and their scores
        public static Dictionary<string, int> TeamScores = new Dictionary<string, int>
        {
            { "Team 1", 0 },
            { "Team 2", 0 },
            { "Team 3", 0 },
            { "Team 4", 0 }
        };

        // Add points to a specific team
        public static void AddPoints(string teamName, int points)
        {
            if (TeamScores.ContainsKey(teamName))
                TeamScores[teamName] += points;
        }

        // Get leaderboard sorted by score (descending)
        public static List<KeyValuePair<string, int>> GetLeaderboard()
        {
            return TeamScores.OrderByDescending(t => t.Value).ToList();
        }

        // Reset all team scores
        public static void ResetLeaderboard()
        {
            var keys = TeamScores.Keys.ToList();
            foreach (var k in keys)
                TeamScores[k] = 0;
        }
    }
}
