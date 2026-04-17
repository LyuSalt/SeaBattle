namespace SeaBattle
{
    class Sea
    {
        public bool beginningOfTheGame; //начало/конец игры
        public event Action<int, int, int, Sea> createPlayers; //событие создать игроков
        //public event Action<> move;

        public Sea (bool beginningOfTheGame)
        {
           this.beginningOfTheGame = beginningOfTheGame;
        }

        public void StartSeaBattle (int countPlayer,int rows, int cols)
        {
            beginningOfTheGame = true;
            Console.WriteLine("Игра началась!");
            createPlayers?.Invoke(countPlayer,rows,cols, this);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Начать игру? 0 - нет, 1 - да");
            int number = int.Parse(Console.ReadLine()!);
            if (number != 1) return;

            Console.WriteLine($"Сколько игроков? Введите количество");
            int countPlayer = int.Parse(Console.ReadLine()!);


            Console.Write("Введите число строк: ");
            int rows = int.Parse(Console.ReadLine()!);
            Console.Write("Введите число столбцов: ");
            int cols = int.Parse(Console.ReadLine()!);

            Sea sea = new Sea(false);
            PlayerManager playerManager = new PlayerManager();
            
            sea.createPlayers += playerManager.CreatePlayers;
            sea.StartSeaBattle(countPlayer, rows, cols);

            //sea.move += playerManager.MakeAMove(??); //подписка на метод хода

            foreach (Player player in playerManager.Players)
            {
                Console.WriteLine($"Игрок: {player._name}, поле {player.playerArea.rows}x{player.playerArea.cols}");
            }

            Console.WriteLine("Игра началась!");

            int alivePlayer = playerManager.GetAlivePlayerCount();

            while (alivePlayer > 1)
            {
                //первым ход делает игрок пол индексом 0 
                int count = 1;

                playerManager.Players[0].MakeMove(playerManager.Players[count]); //игрок сделал ход

                //здесь будет проверка проиграл игрок или нет (есть ли хоть один корабль)
                playerManager.Players[count].GameOver(playerManager.Players[count]);

                if (count != alivePlayer) //проверка count
                    count++;
                else count = 0;
            }
        }
    }
}
