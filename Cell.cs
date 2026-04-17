using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle
{
    internal class Cell
    {
        public int x, y; //координаты
        public event Action<Cell> cellInjury;
        public bool IsDamaged = false; //ранена или нет
        public int X {  get; set; }
        public int Y { get; set; }
      
        public Cell (int x, int y)
        {
            X = x;
            Y = y;
        }
        public void MarkDamaged (Cell cell) //передаём повреждённую клетку
        {
            cell.IsDamaged = true; 
        }
    }
}
