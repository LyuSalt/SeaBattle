using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    internal class ListShip
    {
        public List<Ship> shipList = new List<Ship>();
        public event Action<ListShip>? OnShip; // список координат готов, игра начинается

        public ListShip(/*Ship ship, */List <Ship> shipList)
        {
            //ship.AddShip += CreateListShip;
            this.shipList = shipList;
        }
        public void CreateListShip (Ship ship)
        {
            shipList.Add(ship);
        }
        public void RemoveIfDead(Ship ship)
        {
            if (ship.dead && shipList.Contains (ship)) //если корабль погиб и он есть в списке, то удаляем его из списка кораблей
            {
                shipList.Remove (ship);
            }
        }
    }
}
