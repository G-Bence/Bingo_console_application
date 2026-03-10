namespace Bingo_console_application
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            string[] files =  File.ReadLines("./data/nevek.text").ToArray();
            List<Player> players = new List<Player>();

            foreach (string file in files)
            {
                string[] fileContent = File.ReadAllText("./data/" + file).Split("\n");
                fileContent = fileContent.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                string[,] multiArray = new string[5,5];
;
                for (int i = 0; i < multiArray.GetLength(0); i++)
                {
                    string[] row = fileContent[i].Split(";");
                    for (int j = 0; j < multiArray.GetLength(1); j++)
                    {
                        multiArray[i, j] = row[j].Trim();
                        Console.Write(" " + multiArray[i, j]);
                    }
                
                    Console.WriteLine();
                }
                
                Console.WriteLine("\n");
                players.Add(new Player(file.Replace(".txt", null), multiArray));
            }

            Console.WriteLine("Tsask 4#:\n  Number of players: " + players.Count);

            Console.WriteLine("\nTask 5#:\n  Marking number 50 for player " + players[0].Name);
            //players[0].MarkNumber("6");
            //
            /*players[0].MarkNumber("22");
            players[0].MarkNumber("66");
            players[0].MarkNumber("37");
            players[0].MarkNumber("72");*/
            //
            /*players[0].MarkNumber("2");
            players[0].MarkNumber("8");
            players[0].MarkNumber("11");
            players[0].MarkNumber("12");*/
            //
            /*
            players[0].MarkNumber("X");
            players[0].MarkNumber("52");
            players[0].MarkNumber("76");
            players[0].MarkNumber("75");
            players[0].MarkNumber("27");*/



            //Console.WriteLine(players[0].isValidCombination() ? "Yep" : "Nope");

            numGeneration(players);

            Console.ReadKey();
        }

        static void numGeneration(List<Player> players)
        {
            List<int> pickedNums = new List<int>();
            int pickedNum = 0;
            bool isWinner = false;
            List<Player> winners = new List<Player>();


            do
            {
                do
                {
                    pickedNum = rnd.Next(1, 75);
                } while (pickedNums.Contains(pickedNum));

                foreach (var item in players)
                {


                    item.MarkNumber(pickedNum.ToString());
                    if (item.isValidCombination())
                    {
                        isWinner = true;
                        winners.Add(item);
                        //Console.WriteLine(item.Name);
                    }
                }
                
                pickedNums.Add(pickedNum);

               //Console.WriteLine(pickedNums.Count);

            } while (!isWinner || pickedNums.Count >= 75);

            if (isWinner)
            {
                Console.WriteLine($"\nThe first winner is: {winners[0].Name}");
                Console.WriteLine();
                winners[0].displayWinnerCard();

                if (winners.Count > 1) {
                    Console.WriteLine($"And here are the other winners:");
                    foreach (var item in winners)
                    {
                        Console.WriteLine("\n");
                        Console.WriteLine(item.Name);
                        Console.WriteLine();
                        item.displayWinnerCard();
                    }
                }
            }
            else
            {
                Console.WriteLine("Nobody won");
            }
        }
    }
}
