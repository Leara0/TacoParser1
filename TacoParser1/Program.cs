using GeoCoordinates.Core;

namespace TacoParser1;

class Program
{
    private static readonly ILog logger = new TacoLogger();
    private const string csvPath = "TacoBell-US-AL.csv";
    
    static void Main(string[] args)
    {
        logger.LogInfo("Log initialized");
        
        var lines = File.ReadAllLines(csvPath);
        
        logger.LogInfo($"Lines: {lines[0]}");

        var parser = new TacoParser();
        //linq select transformation using the parse method
        var locations = lines.Select(x => parser.Parse(x)).ToArray();

        ITrackable locA = new TacoBell();
        ITrackable locB = new TacoBell();

        double distance = 0;

        for (int i = 0; i < locations.Length; i++)
        {
            var tacoA = locations[i];
            var coorA = new Coordinate(tacoA.Location.Latitude, tacoA.Location.Longitude, 0);
            for (int j = 0; j < locations.Length; j++)
            {
                var tacoB = locations[j];
                var coorB = new Coordinate(tacoB.Location.Latitude, tacoB.Location.Longitude, 0);

                var currentDistance = coorA.GetDistanceTo(coorB);

                if (currentDistance > distance)
                {
                    locA = tacoA;
                    locB = tacoB;
                    distance = currentDistance;
                }
            }
        }

        Console.WriteLine($"The two furthest Taco Bells are {locA.Name} and {locB.Name}. They are" +
                          $" {distance/1609.34:N2} miles from each other");   

        //Program flow:
        //initialize/open up csv
        //split based on commas
        //send it parser class
        //parser class takes the data and assigns Long and Lat and then created an instance of 
        //tacoBell and sets the name and point and sends back to program class
        //program class creates variables to store distance and 2 tacobells
        //then makes loops to go through all the TBs and find the furthest distance

    }
}