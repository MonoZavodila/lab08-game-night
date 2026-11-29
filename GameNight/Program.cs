using System.ComponentModel;

const string PLAYERS_FILE = "players.txt";
const string POINTS_FILE = "points.txt";
const string HISTORY_FILE = "history.txt";
const int MAX_POINTS = 20;


// Look for the data files next to Program.cs, however the program is started.
string projectFolder = Path.GetFullPath(
Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
Directory.SetCurrentDirectory(projectFolder);


static int LeaderIndex(string[] points)
{
int topScore = 0;
int leaderIndex = 0;
int pointTotal = 0;

    Console.WriteLine("PLAYER".PadRight(15) + "POINTS");

    string[] players = File.ReadAllLines(PLAYERS_FILE);

 for (int i = 0; i < players.Length; i++)
    {
        Console.WriteLine(players[i].PadRight(15) + points[i]);    

        int score = Convert.ToInt32(points[i]);

        if (score > topScore)
        {
            topScore = score;
            leaderIndex = i;
            
        }
    }

foreach (string point in points)
    {
        pointTotal += Convert.ToInt32(point);
    }

Console.WriteLine("Seasons total: " + pointTotal);

return leaderIndex;

}


string[] players = File.ReadAllLines(PLAYERS_FILE);

string[] points = File.ReadAllLines(POINTS_FILE);

int leader = LeaderIndex(points);

Console.WriteLine("Leader: " + players[leader] + " with " + points[leader]);


static int TotalPoints(string[] points)
{
   
    string[] players = File.ReadAllLines(PLAYERS_FILE);


    for (int i = 0; i < points.Length; i++)
    {
        Console.WriteLine("Insert points for " + players[i]);
        
       points[i] = Console.ReadLine();
    }

    return 0;
}

/*
static string HistoryEntry(int night, string winner, int points)
{
    
}





*/