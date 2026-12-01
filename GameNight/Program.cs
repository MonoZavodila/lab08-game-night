/*
* Name: La'Shaye Etheridge
* Course: CSCI 1250, Section 201
* Assignment: Lab 08, Game Night
* Date: December 1, 2026
* Description: Keeps a game night leaderboard in three text files. Shows the
* season so far, records tonight's points, saves the new totals,
* and adds tonight's result to a history that grows every week.
*/


using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO.Pipelines;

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
    int fileLength = File.ReadAllLines(HISTORY_FILE).Length;
    int tonightNumber = fileLength;
    int nightCounter = tonightNumber + 1;

    File.ReadAllLines(HISTORY_FILE);

    Console.WriteLine("=== GAME NIGHT LEADERBOARD ===");

string[] history = File.ReadAllLines(HISTORY_FILE);

if (history.Length == 0) // if/else felt easiest here to display if this is the first night, or one of many nights.
    {
        Console.WriteLine("No nights played yet.");
        Console.WriteLine("Tonight is Night " + nightCounter + "\n");
        
    }
else
    {
        foreach (string h in history)
        {
            Console.WriteLine("Nights Played: " + tonightNumber);
            Console.WriteLine(File.ReadAllText(HISTORY_FILE));
            Console.WriteLine("Tonight is Night " + nightCounter + "\n");

           
        }
    }

// Where part 1 starts

int topScore = 0;
int leaderIndex = 0;
int pointTotal = 0;

    Console.WriteLine("PLAYER".PadRight(15) + "POINTS");

    string[] players = File.ReadAllLines(PLAYERS_FILE);

 for (int i = 0; i < players.Length; i++) // for feels easier to use to ensure it stops at the end of the txt file.
    {
        Console.WriteLine(players[i].PadRight(15) + points[i]);    

        int score = Convert.ToInt32(points[i]);

    
        if (score > topScore)
        {
            topScore = score;
            leaderIndex = i;
            
        }
    }

foreach (string point in points) // foreach will go through every single point in the txt file
    {
        pointTotal += Convert.ToInt32(point);
    }


Console.WriteLine("Leader: " + players[leaderIndex] + " with " + topScore);

Console.WriteLine("Season total: " + pointTotal + "\n");

return nightCounter;

}


string[] players = File.ReadAllLines(PLAYERS_FILE);

string[] points = File.ReadAllLines(POINTS_FILE);

int nightCounter = LeaderIndex(points);




static int TotalPoints(string[] points)
{
    int topScore = 0;
    int leaderIndexTonight = 0;
    int[] tonightsPoints = new int [points.Length];
    string[] players = File.ReadAllLines(PLAYERS_FILE);


    for (int i = 0; i < points.Length; i++) // for ensures it will stop at the end of however long the txt file is.
    {

        Console.WriteLine("Insert points for " + players[i]);
        
        

        bool pointCheck = true;

        while (pointCheck) // I preffered while because I wanted to use a bool to easily change whenever the number enetred is valid.
        {
            int previousPoints = Convert.ToInt32(points[i]);
            tonightsPoints[i] = Convert.ToInt32(Console.ReadLine());

            int score = tonightsPoints[i];

            

             if (tonightsPoints[i] < 0 || tonightsPoints[i] > MAX_POINTS)
             // if makes sense here to me because this text is optional, and if felt like the easiest way to write it.
         {      
            Console.WriteLine("Points must be from 0 to 20.");

            pointCheck = true;
         }

            else
            {
                if (score > topScore) 
                    {
                        topScore = score;
                        leaderIndexTonight = i;

                    }
                    
                    int season = previousPoints + tonightsPoints[i];
                    points[i] = season.ToString();
                    pointCheck = false;
            }
        }

      
    }

 for (int i = 0; i < points.Length; i++) // simplest way for me to write something reoccouring without changing it later due to length changes.
        {
            Console.WriteLine("Points tonight for " + players[i] + ": " +  tonightsPoints[i]);
        }

Console.WriteLine("Tonight's Winner: " + players[leaderIndexTonight] + " with " + topScore);

File.WriteAllLines(POINTS_FILE, points);
Console.WriteLine("\nSaved points.txt.");

    return leaderIndexTonight;

}


int winner = TotalPoints(points);

string winningPlayer = players[winner];

static string HistoryEntry(int nightCounter, string winner, int points)
{
    


Console.WriteLine("Added to history.txt: Night " + nightCounter + ": " + winner + " won with " + points);



    return winner + " won with " + points + " points";
}

string[] entry = { HistoryEntry(nightCounter, winningPlayer, winner) };
File.AppendAllLines(HISTORY_FILE, entry);