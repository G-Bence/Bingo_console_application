using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Bingo_console_application
{
    internal class Player
    {
        private string name;
        private string[,] card_numbers;
        private Dictionary<string, (int, int)> markedNumbers = new Dictionary<string, (int, int)>();

        public Player(string name, string[,] card_numbers)
        {
            this.name = name;
            this.card_numbers = card_numbers;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string[,] CardNumbers
        {
            get { return card_numbers; }
            set { card_numbers = value; }
        }

        public void MarkNumber(string number)
        {
            bool found = false;
            //Dictionary<string, (int, int)> numberPositions = new Dictionary<string, (int, int)>();  

            for (int i = 0; i < card_numbers.GetLength(0); i++)
            {
                for (int j = 0; j < card_numbers.GetLength(1); j++)
                {

                    //Console.WriteLine(card_numbers[i, j]);
                    if (card_numbers[i, j].Trim() == number)
                    {
                        found = true;
                        markedNumbers[number] = (i, j);
                        Console.WriteLine($"Number ({number}) have found at (Row: {i+1}; Col:{j+1})");
                        //break;
                    }
                }
            }
            if(!found)
            {
                Console.WriteLine($"Number ({number}) have not found on the card.");
            }
        }

        public bool isValidCombination()
        {
            bool mainLogic = false;

            for(int i = 0; i < card_numbers.GetLength(0); i++)
            {
                mainLogic = true;
                for (int j = 0; j < card_numbers.GetLength(1); j++)
                {
                    if (!markedNumbers.ContainsKey(card_numbers[i, j]))
                    {
                        mainLogic = false;
                        break;
                    }
                }
            }
            if (mainLogic)
            {
                return mainLogic;
            }

            for (int j = 0; j < card_numbers.GetLength(1); j++)
            {
                mainLogic = true;
                for (int i = 0; i < card_numbers.GetLength(0); i++)
                {
                    if (!markedNumbers.ContainsKey(card_numbers[i, j]))
                    {
                        mainLogic = false;
                        break;
                    }
                }
            }
            if (mainLogic) {
                return mainLogic;
            }


            bool diagonalLogic = true;

            for(int i = 0; i < card_numbers.GetLength(0); i++)
            {
                if (!markedNumbers.ContainsKey(card_numbers[i, i]))
                {
                    diagonalLogic = false;
                    break;
                }
            }
            if (diagonalLogic)
            {
                return diagonalLogic;
            }

            bool reversedLogic = true;
            for (int i = 0; i < card_numbers.GetLength(0); i++)
            {
                if (!markedNumbers.ContainsKey(card_numbers[i, (card_numbers.GetLength(0)-1)- i]))
                {
                    reversedLogic = false;
                    break;
                }
            }
            if (reversedLogic)
            {
                return reversedLogic;
            }

            return false;
        }

        public void displayWinnerCard()
        {
            for (int i = 0; i < card_numbers.GetLength(0); i++)
            {
                for (int j = 0; j < card_numbers.GetLength(1); j++)
                {

                    //Console.WriteLine(card_numbers[i, j]);
                    if (markedNumbers.ContainsKey(card_numbers[i, j].Trim()) || card_numbers[i, j] == "X")
                    {
                        Console.Write(" " + card_numbers[i, j].Trim());
                    }

                    else
                    {
                        Console.Write(" " + "0.");
                    }
                }
                Console.WriteLine();
            }

        }
    }
}
