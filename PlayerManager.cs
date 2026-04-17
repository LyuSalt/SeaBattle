using System.Collections.Generic;

namespace SeaBattle
{
    internal class PlayerManager
    {
        public List<Player> Players { get; } = new List<Player>();

        public void CreatePlayers(int count, int rows, int cols, Sea sea)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Введите имя игрока {i + 1}: ");
                string name = Console.ReadLine()!;

                // Создаём поле и корабли для каждого игрока
                CellArea area = new CellArea(sea, rows, cols);
                List<Ship> ships = area.CreateShipWithShips(); // получаем List<Ship>
                ListShip shipList = new ListShip(ships); // см. ниже

                Player player = new Player(name, false, area, shipList);
                Players.Add(player);
            }
        }

        public int GetAlivePlayerCount() //посчитать сколько игроков живо
        {
            int aliveCount = 0;
            foreach (Player player in Players)
            {
                if (!player._deadPlayer)
                {
                    aliveCount++;
                }
            }
            return aliveCount;
        }  
    }
}