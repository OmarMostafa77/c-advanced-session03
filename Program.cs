using System;
using System.Collections.Generic;

#region Exercise 1: Student Grade Manager

Console.WriteLine("----- Exercise 1 -----");

List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

foreach (int g in grades)
{
    Console.Write(g + " ");
}
Console.WriteLine();
Console.WriteLine("Count: " + grades.Count);
Console.WriteLine("First: " + grades[0]);
Console.WriteLine("Last: " + grades[grades.Count - 1]);

grades.Sort();
foreach (int g in grades)
{
    Console.Write(g + " ");
}
Console.WriteLine();

Console.WriteLine("First grade above 90: " + grades.Find(x => x > 90));

List<int> failed = grades.FindAll(x => x < 75);
Console.WriteLine("Failing grades:");
foreach (int g in failed)
{
    Console.WriteLine(g);
}

grades.RemoveAll(x => x < 75);
Console.WriteLine("Is there 100? " + grades.Contains(100));

List<string> gradesText = new List<string>();
foreach (int g in grades)
{
    gradesText.Add("Grade: " + g);
}
foreach (string s in gradesText)
{
    Console.WriteLine(s);
}

#endregion

#region Exercise 2: Leaderboard

Console.WriteLine("----- Exercise 2 -----");

SortedList<int, string> players = new SortedList<int, string>();
players.Add(500, "Ahmed");
players.Add(200, "Sara");
players.Add(800, "Ali");
players.Add(350, "Mona");

foreach (var p in players)
{
    Console.WriteLine(p.Key + " : " + p.Value);
}

Console.WriteLine("First key: " + players.Keys[0]);
Console.WriteLine("First value: " + players.Values[0]);
Console.WriteLine("500 exists? " + players.ContainsKey(500));

string name;
if (players.TryGetValue(999, out name!))
{
    Console.WriteLine(name);
}
else
{
    Console.WriteLine("Player not found");
}

players.Remove(200);
foreach (var p in players)
{
    Console.WriteLine(p.Key + " : " + p.Value);
}

#endregion

#region Exercise 3: Phone Book

Console.WriteLine("----- Exercise 3 -----");

Dictionary<string, string> phones = new Dictionary<string, string>();
phones.Add("Ahmed", "01000000001");
phones.Add("Sara", "01000000002");
phones.Add("Ali", "01000000003");
phones.Add("Mona", "01000000004");

phones["Omar"] = "01000000005";

try
{
    phones.Add("Ahmed", "01111111111");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

bool isAdded = phones.TryAdd("Sara", "01222222222");
Console.WriteLine("Added? " + isAdded);

if (phones.ContainsKey("Youssef"))
{
    Console.WriteLine(phones["Youssef"]);
}
else
{
    Console.WriteLine("Contact doesn't exist");
}

Console.WriteLine(phones.GetValueOrDefault("Youssef", "Not Found"));

Console.WriteLine(string.Join(", ", phones.Keys));
Console.WriteLine(string.Join(", ", phones.Values));

#endregion

#region Exercise 4: Unique Email Validator

Console.WriteLine("----- Exercise 4 -----");

HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
emails.Add("ahmed@test.com");
emails.Add("AHMED@test.com");
emails.Add("sara@test.com");
emails.Add("Sara@Test.Com");

Console.WriteLine("Count: " + emails.Count);
Console.WriteLine("Only 2 because the comparer ignores capital and small letters");

HashSet<int> setA = new HashSet<int>() { 1, 2, 3, 4, 5 };
HashSet<int> setB = new HashSet<int>() { 4, 5, 6, 7, 8 };

HashSet<int> result = new HashSet<int>(setA);
result.UnionWith(setB);
Console.WriteLine("Union: " + string.Join(", ", result));

result = new HashSet<int>(setA);
result.IntersectWith(setB);
Console.WriteLine("Intersect: " + string.Join(", ", result));

result = new HashSet<int>(setA);
result.ExceptWith(setB);
Console.WriteLine("Except: " + string.Join(", ", result));

HashSet<int> setC = new HashSet<int>() { 1, 2 };
Console.WriteLine("Is subset? " + setC.IsSubsetOf(setA));

#endregion

#region Exercise 5: Print Queue Simulator

Console.WriteLine("----- Exercise 5 -----");

Queue<string> documents = new Queue<string>();
documents.Enqueue("Report.pdf");
documents.Enqueue("Invoice.pdf");
documents.Enqueue("Letter.docx");
documents.Enqueue("Resume.pdf");
documents.Enqueue("Photo.jpg");

foreach (string d in documents)
{
    Console.WriteLine(d);
}
Console.WriteLine("Count: " + documents.Count);
Console.WriteLine("Next: " + documents.Peek());

while (documents.Count > 0)
{
    Console.WriteLine("Printing: " + documents.Dequeue());
}

string doc;
bool dequeued = documents.TryDequeue(out doc);
Console.WriteLine("TryDequeue: " + dequeued);

#endregion

#region Exercise 6: Browser History

Console.WriteLine("----- Exercise 6 -----");

Stack<string> history = new Stack<string>();
history.Push("google.com");
history.Push("github.com");
history.Push("stackoverflow.com");
history.Push("youtube.com");
history.Push("claude.ai");

Console.WriteLine("Current page: " + history.Peek());

for (int i = 0; i < 3; i++)
{
    Console.WriteLine("Leaving: " + history.Pop());
}

Console.WriteLine("Current page: " + history.Peek());

history.Clear();
string url;
bool popped = history.TryPop(out url);
Console.WriteLine("TryPop: " + popped);

#endregion