using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace G_NET_27_Advacned_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1

            // List<int> grates = [85, 92, 78, 95, 88, 70, 100, 65];
            // Console.WriteLine($"Count of list : {grates.Count()}");
            // Console.WriteLine($"The first element : {grates[0]}");
            // Console.WriteLine($"The last element : {grates[^1]}");

            // grates.ForEach(x => Console.Write($"{x} "));
            // //foreach (var item in grates)
            // //{
            // //    Console.Write($"{item},");
            // //}
            // Console.WriteLine();
            // grates.Sort();

            // foreach (var item in grates)
            // {
            //     Console.Write($"{item} ");
            // }

            // Console.WriteLine();
            // int result = grates.Find(X=>X>90);
            // Console.WriteLine(result);

            //var listOfGrates = grates.FindAll(X => X < 75);
            // foreach (var item in listOfGrates)
            // {
            //     Console.Write($" {item}");
            // }

            // Console.WriteLine();

            // grates.RemoveAll(x=>x<75);
            // foreach (var item in grates)
            // {
            //     Console.Write($"{item} ");
            // }
            // Console.WriteLine();
            // bool top = grates.Any(x=>x == 100m);
            // Console.WriteLine($"Has 100 : {top} ");

            // List<string> names = grates.ConvertAll(x => $"Grade: {x}").ToList();
            // names.ForEach(x => Console.WriteLine(x));

            #endregion

            #region Exercise 2
            //SortedList<int, String> players = new() 
            //{
            //    [800] = "Ali",
            //    [500] = "Ahmed",
            //    [350] = "Mona",
            //    [200] = "Sara"
            //};
            //foreach (var item in players)
            //{
            //    Console.WriteLine($"Player: {item.Key}, Score: {item.Value}");
            //}

            //Console.WriteLine($"The first Key {players.Keys[0]}");
            //Console.WriteLine($"The first value {players.Values[0]}");

            //foreach (var item in players.Keys)
            //{
            //    if ( item > 500)
            //    {
            //        break;
            //    }

            //    Console.WriteLine($"Player: {item}, Score: {players[item]}");

            //}

            //players.TryGetValue(999 , out string? name);
            //Console.WriteLine(name);

            //players.Remove(200);

            //foreach (var item in players)
            //{
            //    Console.WriteLine($"Player: {item.Key}, Score: {item.Value}");
            //}


            #endregion

            #region Exercise 3
            //Dictionary<string, string> employee = new()
            //{
            //    ["Ahmed"] = "011324421",
            //    ["Mona"] = "0113244212",
            //    ["Ali"] = "0113244213",
            //    ["sara"] = "0113244214"

            //};

            //employee["Omar"] = "0113244215";

            //try
            //{
            //    employee.Add("Ahmed", "00000000000");
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}

            //bool added = employee.TryAdd("bola", "00000000000");
            //Console.WriteLine($"TryAdd succeeded: {added}");

            //bool result = employee.ContainsKey("Khaled");
            //Console.WriteLine($"Khaled is found :{result}");

            //string? result1 = employee.GetValueOrDefault("Khaled","Not found");
            //Console.WriteLine($"Khaled is found :{result1}");

            //Console.WriteLine(string.Join(" ",employee.Keys));
            //Console.WriteLine(string.Join(" ", employee.Values));



            #endregion

            #region Exercise 4

            //HashSet<string> uniqueName = new(StringComparer.OrdinalIgnoreCase)
            //{
            //    "ahmed@test.com",
            //    "AHMED@test.com",
            //    "sara@test.com",
            //    "Sara@Test.Com"

            //};

            //Console.WriteLine(uniqueName.Count);
            //// after using StringComparer.OrdinalIgnoreCase the count will be 2 because it will ignore the case sensitivity and consider "

            //HashSet<int> setA = [1, 2, 3, 4, 5];
            //HashSet<int> setB = [4, 5, 6, 7, 8];

            //var intersection = new HashSet<int>(setA);
            //intersection.Intersect(setB);


            //Console.WriteLine($"[{string.Join(",", intersection)}]");//4,5

            //var union = new HashSet<int>(setA);
            //union.UnionWith(setB);
            //Console.WriteLine($"[{string.Join(",", union)}]"); //1=>8

            //var difference = new HashSet<int>(setA);
            //difference.ExceptWith(setB);
            //Console.WriteLine($"[{string.Join(",",difference)}]");
            ////1,2,3

            //HashSet<int> setC = [1, 2];
            //bool result = setC.IsSubsetOf(setA);
            //Console.WriteLine(result);
            #endregion

            #region Exercise 5
            // Queue<string> documents = new();
            // documents.Enqueue("Report.pdf");
            // documents.Enqueue("Invoice.pdf");
            // documents.Enqueue("Letter.docx");
            // documents.Enqueue("Resume.pdf");
            // documents.Enqueue("Photo.jpg");
            // foreach (var item in documents)
            // {
            //     Console.WriteLine(item);
            // }
            // Console.WriteLine(documents.Count);

            // documents.Peek();
            // Console.WriteLine($"Next : {documents.Peek()}");

            // while (documents.Count > 0)
            //     Console.WriteLine($"Printing: {documents.Dequeue()}");

            //bool res = documents.TryDequeue(out string? result);
            // Console.WriteLine($" res : {res}  &%&  result : {result}");


            #endregion

            #region Exercise 6
            //Stack<string> browserHistory = new();
            //browserHistory.Push("google.com");
            //browserHistory.Push("github.com");
            //browserHistory.Push("stackoverflow.com");
            //browserHistory.Push("youtube.com");
            //browserHistory.Push("claude.ai");

            //browserHistory.Peek();
            //Console.WriteLine($" Top : {browserHistory.Peek()}");

            // for(int i = 0; i <= 2; i++)
            //    Console.WriteLine(browserHistory.Pop());

            //Console.WriteLine("********After back--------");

            //    foreach (var site in browserHistory)
            //{
            //    Console.WriteLine(site);
            //}

            //    browserHistory.Pop();
            //    browserHistory.Pop();

            //bool result = browserHistory.TryPop(out string? result1);
            //Console.WriteLine($"TryPop result : {result} && result1 : {result1}");



            #endregion

        }
    }
}
