using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class Board
    {
        public char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        
         
        public void CreateBoard()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("                _________________                 ");
            Console.WriteLine("               |     |     |     |                 ");
            Console.WriteLine("               |  " + board[0] + "  |  " + board[1] + "  |  " + board[2] + "  |             ");
            Console.WriteLine("               |_____|_____|_____|             ");
            Console.WriteLine("               |     |     |     |                 ");
            Console.WriteLine("               |  " + board[3] + "  |  " + board[4] + "  |  " + board[5] + "  |             ");
            Console.WriteLine("               |_____|_____|_____|             ");
            Console.WriteLine("               |     |     |     |                 ");
            Console.WriteLine("               |  " + board[6] + "  |  " + board[7] + "  |  " + board[8] + "  |             ");
            Console.WriteLine("               |_____|_____|_____|                 ");            
            Console.WriteLine();
        }
        
    }
}
