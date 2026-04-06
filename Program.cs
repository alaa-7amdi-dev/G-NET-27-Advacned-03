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
            SortedList<int, String> players = new() 
            {
                [800] = "Ali",
                [500] = "Ahmed",
                [350] = "Mona",
                [200] = "Sara"
            };
            foreach (var item in players)
            {
                Console.WriteLine($"Player: {item.Key}, Score: {item.Value}");
            }

            Console.WriteLine($"The first Key {players.Keys[0]}");
            Console.WriteLine($"The first value {players.Values[0]}");

            foreach (var item in players.Keys)
            {
                if ( item > 500)
                {
                    break;
                }

                Console.WriteLine($"Player: {item}, Score: {players[item]}");

            }

            players.TryGetValue(999 , out string? name);
            Console.WriteLine(name);

            players.Remove(200);

            foreach (var item in players)
            {
                Console.WriteLine($"Player: {item.Key}, Score: {item.Value}");
            }


            #endregion
        }
    }
}
