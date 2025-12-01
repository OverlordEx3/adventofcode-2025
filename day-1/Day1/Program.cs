const int MAX_DIAL_VALUE = 100;

/* Initial index */
var currentIndex = 50;
var zeroCrossings = 0;

var file = File.OpenRead("Rotations.txt");
var reader = new StreamReader(file);
using (reader)
{
    var line = await reader.ReadLineAsync();
    while (line != null)
    {
        line = line.TrimEnd();

        if(line.Length < 2)
        {
            line = await reader.ReadLineAsync();
            continue;
        }

        var direction = line[0];
        var amount = int.Parse(line[1..]);
        switch (direction)
        {
            case 'L':
                currentIndex = MoveLeft(currentIndex, amount, ref zeroCrossings);
                break;

            case 'R':
                currentIndex = MoveRight(currentIndex, amount, ref zeroCrossings);
                break;

            default: break;
        }


        line = await reader.ReadLineAsync(); 
    }

    Console.WriteLine("Password is: {0}", zeroCrossings);
}

static int MoveLeft(int currentIndex, int amount, ref int zeroCrossings)
{
    var substraction = currentIndex - amount;
    var result = ((substraction % MAX_DIAL_VALUE) + MAX_DIAL_VALUE) % MAX_DIAL_VALUE;
    if (result == 0)
    {
        zeroCrossings++;
    }

    return result;
}

static int MoveRight(int currentIndex, int amount, ref int zeroCrossings)
{
    var result = (currentIndex + amount) % MAX_DIAL_VALUE;
    if (result == 0)
    {
        zeroCrossings++;
    }

    return result;
}