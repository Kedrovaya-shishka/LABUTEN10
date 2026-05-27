////1
//Console.Write("Введите количество элементов первого списка: ");
//int n = int.Parse(Console.ReadLine()!);
//SortedSet<int> set1 = new SortedSet<int>();
//Console.WriteLine("Введите элементы первого списка:");
//for (int i = 0; i < n; i++)
//{
//    set1.Add(int.Parse(Console.ReadLine()!));
//}
//Console.Write("Введите количество элементов второго списка: ");
//int m = int.Parse(Console.ReadLine()!);
//SortedSet<int> set2 = new SortedSet<int>();
//Console.WriteLine("Введите элементы второго списка:");
//for (int i = 0; i < m; i++)
//{
//    set2.Add(int.Parse(Console.ReadLine()!));
//}
//var result = set1.Intersect(set2);
//Console.WriteLine("Общие элементы:");
//foreach (int x in result)
//{
//    Console.Write(x + " ");
//}
////2
Console.Write("Введите количество записей: ");
int n = int.Parse(Console.ReadLine()!);
Dictionary<string, int> votes = new Dictionary<string, int>();
for (int i = 0; i < n; i++)
{
    Console.WriteLine("Введите фамилию кандидата и количество голосов:");
    string[] data = Console.ReadLine()!.Split();
    string name = data[0];
    int count = int.Parse(data[1]);
    if (votes.ContainsKey(name))
    {
        votes[name] += count;
    }
    else
    {
        votes.Add(name, count);
    }
}
var sorted = votes.OrderBy(x => x.Key);
Console.WriteLine("Итоги выборов:");
foreach (var item in sorted)
{
    Console.WriteLine(item.Key + " " + item.Value);
}