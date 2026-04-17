using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    internal class CellArea
    {
        public int rows, cols;
        public int countCell;
        public List<Cell> seaCell = new List<Cell>(); //список клеток
        public event Action<List<Cell>, int, int>? createShip;
       

        public CellArea(Sea sea, int rows, int cols) 
        {
            this.rows = rows;
            this.cols = cols;
        }

        public void CreateSea (bool start)
        {
            countCell = rows * cols;

            for (int i = 0; i < countCell; i++)
            {
                seaCell.Add(new Cell(i / cols, i % cols)); //формируем список клеток
            }
            Console.WriteLine($"Создано поле из {countCell} клеток");
        }

        public List<Ship> CreateShipWithShips() // создание списка кораблей
        {
            List<Ship> ships = new List<Ship>();
            int numberOfShips = rows + 1; // сколько кораблей у игрока

            Console.WriteLine($"Будет создано {numberOfShips} кораблей");

            for (int i = 0; i < numberOfShips; i++)
            {
                Console.WriteLine($"Количество палуб для корабля {i + 1}: ");
                int decks = int.Parse(Console.ReadLine()!);

                // Создаём один корабль
                Ship ship = new Ship(this, decks, 0);
                ship.CreatShipOnTheSea(seaCell, cols, decks); // заполняем его палубы и координаты
                ships.Add(ship); //добавляем в список
            }
            return ships; //возвращаем список кораблей
        }
    }
}
