using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

class Program
{
    // vytvori globalni seznam pro ulozeni vsech reseni
    static List<char[,]> solutions = new List<char[,]>();

    //KUN!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    static int knightSolutions = 0; //pocitadlo vsech nalezenych reseni kone
    static int maxKnightSolutions = 10; //maximalni pocet reseni
    static bool stopSearch = false; //flag pro zastaveni vypoctu
    static Stopwatch timer = new Stopwatch(); //casovac pro mereni doby vypoctu

    static void Main()
    {
        // vyzve uzivatele k zadani velikosti sachovnice (10 neprevysovat!!! ale neni nastaven limit) ?v budoucnu pridat?
        Console.Write("Enter board width: ");
        int width = int.Parse(Console.ReadLine()); //prevod asi stringu? na integer

        Console.Write("Enter board height: ");
        int height = int.Parse(Console.ReadLine()); //prevod asi stringu? na integer

        // vypocita maximalni pocet dam podle mensiho rozmeru sachovnice
        int maxQueens = Math.Min(height, width);

        // vytvori prazdnou sachovnici o velikosti height x width
        char[,] board = new char[height, width]; //mega board

        // naplni kazdou bunku znakem "X"
        for (int row = 0; row < height; row++) //tohle je prazdny 
        {
            for (int col = 0; col < width; col++)
            {
                board[row, col] = 'X';
            }
        }

        // vypise prazdnou sachovnici (8*x na 8*x)
        PrintBoard(board);

        // vypise popisek pod tabulkou
        Console.WriteLine("\nLegend:");
        Console.WriteLine("X = empty cell");
        Console.WriteLine("Q = queen\n");

        // spusti rekurzivni hledani skutecnych reseni
        Solve(board, 0, maxQueens, height, width);

        // odstrani vsechna reseni, ktera nemaji alespon 8 dam
        solutions.RemoveAll(boardSol => !CheckFullBoard(boardSol, 8));

        // vypise pocet skutecnych reseni nebo zpravu, ze nejsou
        if (solutions.Count > 0)
        {
            Console.WriteLine($"Valid solutions with at least 8 queens: {solutions.Count}\n");

            // vypise vsechna reseni
            int count = 1;
            foreach (char[,] solution in solutions)
            {
                Console.WriteLine($"Solution {count++}:");
                PrintBoard(solution);
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("No valid solutions found with at least 8 queens.");
        }

        // vypise ciselne oznacenou tabulku pro vyber startu kone
        Console.WriteLine("\nEnter starting position for Knight (1 - " + (width * height) + "):");
        PrintNumberedBoard(height, width); //vypise tabulku kde kazda bunka ma svoje cislo

        // nacte vybranou pozici
        int startPos = int.Parse(Console.ReadLine()); //uzivatel zada cislo bunek

        // vypocita pozici podle cisla
        int startRow = (startPos - 1) / width; // radek (y)
        int startCol = (startPos - 1) % width; // sloupec (x)

        Console.WriteLine($"\nStarting Knight's Tour from position {startPos} (Row {startRow}, Col {startCol})...\n");

        // spusti algoritmus kone z dane pozice
        StartKnightsTour(height, width, startRow, startCol);
    }

    // rekurzivni(opakuje se proste no) funkce pro hledani reseni pomoci backtrackingu 
    static void Solve(char[,] board, int row, int maxQueens, int height, int width)
    {
        // pokud jsme umistili vsechny mozne damy, ulozime kopii reseni (pro output!)
        if (row == maxQueens)
        {
            char[,] copy = new char[height, width];
            Array.Copy(board, copy, board.Length);
            solutions.Add(copy);
            return;
        }

        // zkousi kazdy sloupec v danem radku
        for (int col = 0; col < width; col++)
        {
            if (IsSafe(board, row, col, height, width))
            {
                // umisti damu
                board[row, col] = 'Q';

                // vola dalsi radek
                Solve(board, row + 1, maxQueens, height, width);

                // odstrani damu (backtracking)
                board[row, col] = 'X';
            }
        }
    }

    // kontroluje, jestli je pozice bezpecna pro umisteni damy
    static bool IsSafe(char[,] board, int row, int col, int height, int width)
    {
        // kontrola stejneho radku
        for (int j = 0; j < width; j++)
        {
            if (board[row, j] == 'Q')
                return false;
        }

        // kontrola stejneho sloupce
        for (int i = 0; i < height; i++)
        {
            if (board[i, col] == 'Q')
                return false;
        }

        // kontrola leve diagonaly nahoru
        for (int i = row - 1, j = col - 1; i >= 0 && j >= 0; i--, j--)
        {
            if (board[i, j] == 'Q')
                return false;
        }

        // kontrola prave diagonaly nahoru
        for (int i = row - 1, j = col + 1; i >= 0 && j < width; i--, j++)
        {
            if (board[i, j] == 'Q')
                return false;
        }

        // kontrola leve diagonaly dolu
        for (int i = row + 1, j = col - 1; i < height && j >= 0; i++, j--)
        {
            if (board[i, j] == 'Q')
                return false;
        }

        // kontrola prave diagonaly dolu
        for (int i = row + 1, j = col + 1; i < height && j < width; i++, j++)
        {
            if (board[i, j] == 'Q')
                return false;
        }

        // pozice je bezpecna
        return true;
    }

    // funkce pro vypis sachovnice
    static void PrintBoard(char[,] board)
    {
        int height = board.GetLength(0);
        int width = board.GetLength(1);

        // projde vsechny bunky a vypise je s mezerami
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                Console.Write(board[row, col] + " ");
            }
            Console.WriteLine(); //presun na dalsi radek po dokonceni radku
        }
    }

    // nova funkce pro kontrolu poctu dam na sachovnici
    static bool CheckFullBoard(char[,] board, int requiredQueens)
    {
        int count = 0;
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] == 'Q')
                    count++;
            }
        }
        return count >= requiredQueens;
    }

    static void StartKnightsTour(int rows, int cols, int startRow, int startCol)
    {
        int[,] board = new int[rows, cols]; //vytvor board
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                board[i, j] = 0; //prazdne bunky jsou vsechny znaceny hodnotou 0, pokud tam uz byl, hodnota neni 0!

        int[] moveX = { 2, 1, -1, -2, -2, -1, 1, 2 }; //move sety
        int[] moveY = { 1, 2, 2, 1, -1, -2, -2, -1 }; //move sety pro y (shodny pocet kombinaci)

        board[startRow, startCol] = 1; // nastav zacatek podle vstupu uzivatele

        timer.Start(); //zacne mereni casu

        // spusti vlakno pro vypis aktualniho casu
        Thread timeThread = new Thread(UpdateTimer);
        timeThread.Start();

        Console.WriteLine("\ncalculating possible knight tours, please wait...\n"); //vypise informaci o vypoctu

        SolveKnightsTour(board, startCol, startRow, 1, moveX, moveY, rows, cols); //spusti hledani vsech reseni

        stopSearch = true; //zastavi casovac a vlakno po dokonceni vypoctu
        timer.Stop();

        Console.WriteLine($"\nfinished in {timer.Elapsed.TotalSeconds:F2} seconds\n"); //vypise cas
    }

    static void SolveKnightsTour(int[,] board, int x, int y, int moveNum, int[] moveX, int[] moveY, int rows, int cols) //miluju integery pan integer prosim vemte si me
    {
        if (stopSearch) return; //pokud se ma zastavit, ukonci hned

        if (moveNum == rows * cols) //pokud je plna sachovnice
        {
            knightSolutions++; //zvys pocitadlo reseni

            Console.WriteLine($"\nsolution {knightSolutions}:");
            PrintKnightsTour(board);
            Console.WriteLine();

            if (knightSolutions >= maxKnightSolutions)
            {
                stopSearch = true; //zastavi dalsi hledani
                return;
            }

            return;
        }

        for (int i = 0; i < 8; i++) //zkusi vsechny move sety jestli tam muze
        {
            int nextX = x + moveX[i];
            int nextY = y + moveY[i];

            if (IsValidKnightMove(nextX, nextY, board, rows, cols)) //muzes sem??
            {
                board[nextY, nextX] = moveNum + 1; //oznaci tah
                SolveKnightsTour(board, nextX, nextY, moveNum + 1, moveX, moveY, rows, cols); //rekurze
                board[nextY, nextX] = 0; //backtrack

                if (stopSearch) return; //pokud mame dost, ukonci
            }
        }
    }

    static bool IsValidKnightMove(int x, int y, int[,] board, int rows, int cols)
    {
        return (x >= 0 && y >= 0 && x < cols && y < rows && board[y, x] == 0); //jsi na tabuli (x a y)? byl jsi tady uz? 
    }

    static void PrintKnightsTour(int[,] board) //vypis vsechny vypocitane solutiony
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);

        for (int y = 0; y < rows; y++) //projde vsechny radky boardu
        {
            for (int x = 0; x < cols; x++) //projde vsechny sloupce boardu
            {
                Console.Write($"{board[y, x],3} "); //vypise cislo pohybu s mezerou
            }
            Console.WriteLine(); //po kazdem radku presune kurzor na novy radek
        }
    }

    static void PrintNumberedBoard(int rows, int cols)
    {
        int number = 1; //zacina od 1
        for (int row = 0; row < rows; row++) //projde kazdy radek
        {
            for (int col = 0; col < cols; col++) //projde kazdy sloupec
            {
                Console.Write($"{number,3} "); //vypise cislo bunky s mezerou
                number++; //zvysi cislo pro dalsi bunku
            }
            Console.WriteLine(); //novy radek
        }
        Console.WriteLine(); //mezera pod tabulkou
    }

    static void UpdateTimer()
    {
        while (!stopSearch)
        {
            Console.Write($"\rTime elapsed: {timer.Elapsed.TotalSeconds:F2} seconds"); //vypise aktualni cas
            Thread.Sleep(1000); //aktualizuje kazdou sekundu
        }
    }
}

//program funguje pomocí backtrackingu, začne na zadaném místě (uživatelem), a projede pomocí zadaných move setů (soubor hodnot), kde je možná validní buňka na umístění dalšího kroku. podmínky pro validaci jsou:
//jsi na tabuli v daném rozmezí? byl jsi na tomto místě už? (místa na kterých kůň nebyl jsou označena "0", místa na kterých byl se označí jako číslo pořadí pohybu.
//pokud při vybírání dalšího kroku pomocí movesetů není žádný možný krok, backtrackne na minulé políčko a tam zkusí další možný. (pokud se to opět nevydaří, backtrackne opět na předešlejší krok.) takto backtracking funguje až k úplnému začátku.
//po úspěšném vyplnění tabule program vypíše všechny možné řešení a jejich počet.
