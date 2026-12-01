List<int> lines = [.. File.ReadLines("day1/day1.txt").Select(int.Parse)];

Dictionary<int, int> counter = [];

foreach (var key in lines)
{
  int count = counter.GetValueOrDefault(key, 0);
  counter[key] = count + 1;
}

int[] sorted = [.. counter.OrderByDescending(kvp => kvp.Value).Select(kvp => kvp.Key)];

int most = sorted[0..3].Aggregate(1, (acc, elem) => acc * elem);
int least = sorted[^3..^0].Aggregate(1, (acc, elem) => acc * elem);

Console.WriteLine(most);
Console.WriteLine(least);