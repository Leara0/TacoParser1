namespace TacoParser1;

public class TacoParser
{
    private readonly ILog logger = new TacoLogger();

    public ITrackable Parse(string line)
    {
        var cells = line.Split(',');

        if (cells.Length < 3)
        {
            logger.LogError($"There are only {cells.Length} cells.");
            return null;
        }

        var latitude = double.Parse(cells[0]);
        var longitude = double.Parse(cells[1]);
        var location = cells[2];

        var tacoBell = new TacoBell();
        tacoBell.Name = location;
        tacoBell.Location = new Point();
        tacoBell.Location.Latitude = latitude;
        tacoBell.Location.Longitude = longitude;

        return tacoBell;
    }
}