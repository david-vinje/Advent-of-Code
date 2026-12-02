char[] program = File.ReadAllText("day2/day2.txt").ToCharArray();

char[] pattern = ['r', 'o', 'y', 'g', 'b', 'v'];

string sortedPattern = "rvbgyo";

var sortedProgram = program.OrderBy(sortedPattern.IndexOf).ToArray();

int Compute(char[] program)
{
  int index = 0, total = 0;
  foreach (char waypoint in program)
  {
    int count = 0;
    do
    {
      index = (index + 1) % pattern.Length;
      count++;
    } while (pattern[index] != waypoint);
    // Console.WriteLine(waypoint + ": " + count);
    total += count;
  }
  return total;
}

Console.WriteLine("Part one: " + Compute(program));
Console.WriteLine("Part two: " + Compute(sortedProgram));
