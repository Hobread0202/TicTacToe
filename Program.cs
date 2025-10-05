using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //메인 화면 출력
            Console.SetWindowSize(60, 25);
            Console.SetBufferSize(60, 25);
            Console.WriteLine("\r\n _____  _         _____                _____              \r\n|_   _|(_)       |_   _|              |_   _|             \r\n  | |   _   ___    | |    __ _   ___    | |    ___    ___ \r\n  | |  | | / __|   | |   / _` | / __|   | |   / _ \\  / _ \\\r\n  | |  | || (__    | |  | (_| || (__    | |  | (_) ||  __/\r\n  \\_/  |_| \\___|   \\_/   \\__,_| \\___|   \\_/   \\___/  \\___|\r\n                                                          \r\n                                                          \r\n");
            
            Console.WriteLine("게임을 시작하려면 아무키나 눌러주세요");
            Console.ReadKey();
            
            bool gameRun = true;
            
            while (gameRun)
            {
                Board board = new Board();      //보드 생성
                board.createBoard();
            
            }
            
            
    
        }
    }
}
