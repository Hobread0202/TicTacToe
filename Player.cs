using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    class Player
    {
        public void playerPick()
        {            
            bool input = int.TryParse(Console.ReadLine(), out int num);
            int index = num - 1;

            while (true)
            {
                if (input == false || num < 1 || num > 9)
                {
                    Console.WriteLine("1 ~ 9를 입력하여 주십시요");
                    continue;
                }
                //else if ()
                {

                }
            }
        }
    }
}
