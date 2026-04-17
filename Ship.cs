using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    internal class Ship
    {
       public bool dead = false;
       public int numberOfDecks; //кол-во палуб
       public int damageDecks; //кол-во ранений
       public List<Cell> coordinates = new List<Cell>();

       public event Action<Ship>? AddShip; //добавить корабль в список
       
        public Ship(CellArea area, int numberOfDecks, int damageDecks)
        {
            area.createShip += CreatShipOnTheSea;
            this.numberOfDecks = numberOfDecks;
            this.damageDecks = 0;
        }

        public void CreatShipOnTheSea(List<Cell> seaCells, int cols, int numberOfCards) // добавление в список координат
        {
            Console.WriteLine($"Корабль с {numberOfCards} палубами.");
                int decks = numberOfDecks;
                do
                {
                    Console.Write($"Введите координаты {decks}-й палубы (X Y): ");
                    string[] input = Console.ReadLine()!.Split(' ');

                    int x = int.Parse(input[0]);
                    int y = int.Parse(input[1]);

                    Cell? cell = null;
                    foreach (Cell c in seaCells)
                    {
                        if (c.X == x && c.Y == y)
                        {
                            cell = c;
                            break;
                        }
                    }
                    if (cell != null)
                    {
                        coordinates.Add(cell);
                        Console.WriteLine($"Добавлена клетка ({x}, {y})");
                    }
                    else
                    {
                        Console.WriteLine("Клетка не найдена! Попробуйте снова.");
                        continue;  // Повторяем для этой палубы
                    }
                    decks--;
                } while (decks > 0);
                Console.WriteLine($"Корабль с {numberOfDecks} палубами создан!");
        }
        public void TakeDamage (Player target,Cell c) //попадание по кораблю
        {
            if (coordinates.Contains(c))
            {
                damageDecks++;
                if (damageDecks >= numberOfDecks)
                {
                    dead = true;
                    target?.shipsPlayer?.RemoveIfDead(this);
                }
            }
        }
    }
}
