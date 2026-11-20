var path = "aoc-2025/day1/day1.txt";

var lines = File.ReadLines(path);

var count = 0;
var point = 50;

static (int point, int count) turn1(int point, char direction, int distance, int count)
{
  distance %= 100;
  if (direction == 'L')
  {
    point -= distance;
  }
  else
  {
    point += distance;
  }
  point %= 100;
  if (point == 0)
  {
    count++;
    Console.WriteLine(direction + distance + " " + count);
  }
  return (point, count);
}

static (int point, int count) turn2(int point, char direction, int distance, int count)
{
  while (distance-- > 0)
  {
    if (direction == 'L')
    {
      if (--point < 0)
      {
        count++;
        point = 99;
      }
    }
    else if(++point > 99)
    {
      count++;
      point = 0;
    }
  }
  return (point, count);
}

foreach (var line in lines)
{
  var direction = line[0];
  var distance = int.Parse(line[1..]);
  (point, count) = turn1(point, direction, distance, count);
  // (point, count) = turn2(point, direction, distance, count);
}

Console.WriteLine(count);


