using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    internal class Player
    {
        public string? _name;
        public bool _deadPlayer = false;
        public CellArea? playerArea;
        public ListShip? shipsPlayer;
        List <Player> players;
        
        public Player(string _name, bool _deadPlayer, CellArea playerArea, ListShip shipsPlayer)
        {
            //sea.createPlayers += createPlayer;
            this._name = _name;
            this._deadPlayer = _deadPlayer;
            this.playerArea = playerArea;
            this.shipsPlayer = shipsPlayer;
        }

        public void MakeMove (Player target) //сделать ход
        {
            bool validMove = false;
            while (!validMove)
            {
                Console.WriteLine("Введите координаты клетки для удара:");
                int x = int.Parse(Console.ReadLine()!);
                int y = int.Parse(Console.ReadLine()!);

                Cell? foundCell = null;

                foreach (Cell c in target.playerArea.seaCell) //перебираем каждую клетку поля противника
                {
                    if (c.X == x && c.Y == y)
                    {
                        foundCell = c;
                        break;
                    }
                }

                if (foundCell == null)
                {
                    Console.WriteLine("Такой клетки нет на поле. Попробуйте снова.");
                    continue;
                }

                if (foundCell.IsDamaged)
                {
                    Console.WriteLine("Эта клетка уже выбиралась. Выберите другую.");
                    continue;
                }

                // Всё хорошо: клетка существует и не мечена
                var ship = target.shipsPlayer.shipList.FirstOrDefault(s => s.coordinates.Contains(foundCell));

                if (ship != null)
                {
                    ship.TakeDamage(this, foundCell);
                    foundCell.MarkDamaged(foundCell);
                    Console.WriteLine("Попадание!");
                }
                else
                {
                    foundCell.MarkDamaged(foundCell);
                    Console.WriteLine("Мимо!");
                }

                validMove = true; // Выход из цикла
            }
        }
        
        public bool GameOver (Player player)
        {
            bool _gameOver = false;
            var result = player.shipsPlayer?.shipList;
            if (result == null || result.Count == 0) // nul = список вообще не инициализирован
            {
                _gameOver = true;
            }
            return _gameOver;
        }
    }
}
