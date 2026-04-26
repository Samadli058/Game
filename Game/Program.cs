using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Game
{
    public class Gamee
    {
        public string Gamer1 { get; set; }
        public string Gamer2 { get; set; }
        public char[][] Board { get; set; }
        public char Symbol { get; set; }
    }

    public class Program
    {
        static int LocalPort;
        static int RemotePort;
        static IPAddress RemoteIp;
        static string MyName;
        static string OtherName;
        static char MySymbol;
        static char OtherSymbol;
        static bool GameStarted = false;
        static bool MyTurn = false;
        
        static char[][] Board = new char[3][];

        static void Main(string[] args)
        {
            Console.Title = "Game";

            for (int i = 0; i < 3; i++)
            {
                Board[i] = new char[3];

                for (int j = 0; j < 3; j++)
                {
                    Board[i][j] = ' ';
                }
            }

            Console.Write("Enter your name: ");
            MyName = Console.ReadLine();

            Console.Write("Enter IP address: ");
            RemoteIp = IPAddress.Parse(Console.ReadLine());

            Console.Write("Enter local port: ");
            LocalPort = int.Parse(Console.ReadLine());

            Console.Write("Enter remote port: ");
            RemotePort = int.Parse(Console.ReadLine());

            Task.Factory.StartNew(Listen, TaskCreationOptions.LongRunning);

            Gamee game = new Gamee();
            game.Gamer1 = MyName;
            game.Gamer2 = "";
            game.Board = Board;
            game.Symbol = 'J';

            Send(game);

            while (true)
            {
                if (GameStarted == false)
                {
                    Console.WriteLine("Waiting for opponent...");
                    Thread.Sleep(1000);
                }
                else
                {
                    if (MyTurn == true)
                    {
                        Console.Clear();

                        Console.WriteLine(MyName + " (" + MySymbol + ") vs " + OtherName);
                        Console.WriteLine();

                        Console.WriteLine("  0 1 2");

                        for (int i = 0; i < 3; i++)
                        {
                            Console.Write(i + " ");

                            for (int j = 0; j < 3; j++)
                            {
                                Console.Write(Board[i][j] + " ");
                            }

                            Console.WriteLine();
                        }

                        Console.Write(MyName + " (" + MySymbol + ") enter row and column: ");

                        string text = Console.ReadLine();
                        string[] arr = text.Split(' ');

                        int row = int.Parse(arr[0]);
                        int col = int.Parse(arr[1]);

                        if (Board[row][col] == ' ')
                        {
                            Board[row][col] = MySymbol;

                            Gamee move = new Gamee();
                            move.Gamer1 = MyName;
                            move.Gamer2 = OtherName;
                            move.Board = Board;
                            move.Symbol = MySymbol;

                            Send(move);

                            if (CheckWin(MySymbol) == true)
                            {
                                Console.Clear();

                                Console.WriteLine(MyName + " (" + MySymbol + ") vs " + OtherName);
                                Console.WriteLine();

                                Console.WriteLine("  0 1 2");

                                for (int i = 0; i < 3; i++)
                                {
                                    Console.Write(i + " ");

                                    for (int j = 0; j < 3; j++)
                                    {
                                        Console.Write(Board[i][j] + " ");
                                    }

                                    Console.WriteLine();
                                }

                                Console.WriteLine("You win!");
                                break;
                            }

                            if (CheckDraw() == true)
                            {
                                Console.WriteLine("Draw!");
                                break;
                            }

                            MyTurn = false;
                        }
                    }
                }
            }
        }

        static void Send(Gamee game)
        {
            try
            {
                using UdpClient client = new UdpClient();

                IPEndPoint endPoint = new IPEndPoint(RemoteIp, RemotePort);

                string json = JsonSerializer.Serialize(game);
                byte[] bytes = Encoding.UTF8.GetBytes(json);

                client.Send(bytes, bytes.Length, endPoint);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void Listen()
        {
            try
            {
                using UdpClient client = new UdpClient(LocalPort);
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);

                while (true)
                {
                    byte[] bytes = client.Receive(ref endPoint);
                    string json = Encoding.UTF8.GetString(bytes);

                    Gamee game = JsonSerializer.Deserialize<Gamee>(json);

                    Console.WriteLine("Received: " + game.Gamer1);

                    if (game.Symbol == 'J')
                    {
                        OtherName = game.Gamer1;

                        if (GameStarted == false)
                        {
                            MySymbol = 'X';
                            OtherSymbol = 'O';
                            MyTurn = true;
                            GameStarted = true;

                            Gamee answer = new Gamee();
                            answer.Gamer1 = MyName;
                            answer.Gamer2 = OtherName;
                            answer.Board = Board;
                            answer.Symbol = 'R';

                            Send(answer);
                        }
                    }
                    else if (game.Symbol == 'R')
                    {
                        OtherName = game.Gamer1;

                        if (GameStarted == false)
                        {
                            MySymbol = 'O';
                            OtherSymbol = 'X';
                            MyTurn = false;
                            GameStarted = true;
                        }
                    }
                    else
                    {
                        Board = game.Board;

                        if (CheckWin(OtherSymbol) == true)
                        {
                            Console.Clear();

                            Console.WriteLine(MyName + " (" + MySymbol + ") vs " + OtherName);
                            Console.WriteLine();

                            Console.WriteLine("  0 1 2");

                            for (int i = 0; i < 3; i++)
                            {
                                Console.Write(i + " ");

                                for (int j = 0; j < 3; j++)
                                {
                                    Console.Write(Board[i][j] + " ");
                                }

                                Console.WriteLine();
                            }

                            Console.WriteLine("YOU LOSE!");
                            Environment.Exit(0);
                        }

                        if (CheckDraw() == true)
                        {
                            Console.WriteLine("DRAW!");
                            Environment.Exit(0);
                        }

                        MyTurn = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static bool CheckWin(char s)
        {
            for (int i = 0; i < 3; i++)
            {
                if (Board[i][0] == s && Board[i][1] == s && Board[i][2] == s)
                {
                    return true;
                }

                if (Board[0][i] == s && Board[1][i] == s && Board[2][i] == s)
                {
                    return true;
                }
            }

            if (Board[0][0] == s && Board[1][1] == s && Board[2][2] == s)
            {
                return true;
            }

            if (Board[0][2] == s && Board[1][1] == s && Board[2][0] == s)
            {
                return true;
            }

            return false;
        }

        static bool CheckDraw()
        {
            for (int i = 0; i < Board.Length; i++)
            {
                for (int j = 0; j < Board[i].Length; j++)
                {
                    if (Board[i][j] == ' ')
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}