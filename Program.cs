using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.SetWindowSize(60, 25);
            Console.SetBufferSize(60, 25);



            while (true)
            {
                //메인 화면 출력
                Console.WriteLine("\r\n _____  _         _____                _____              \r\n|_   _|(_)       |_   _|              |_   _|             \r\n  | |   _   ___    | |    __ _   ___    | |    ___    ___ \r\n  | |  | | / __|   | |   / _` | / __|   | |   / _ \\  / _ \\\r\n  | |  | || (__    | |  | (_| || (__    | |  | (_) ||  __/\r\n  \\_/  |_| \\___|   \\_/   \\__,_| \\___|   \\_/   \\___/  \\___|\r\n                                                          \r\n                                                          \r\n");

                Console.WriteLine("게임을 시작하려면 아무키나 눌러주세요");
                Console.ReadKey();

                //객체 생성
                Board board = new Board();      
                Player player = new Player();
                Computer computer = new Computer();

                while (true)
                {                    
                    board.CreateBoard();
                    Console.WriteLine("숫자를 선택하고 엔터를 눌러주세요");


                    bool input = int.TryParse(Console.ReadLine(), out int num); //입력값 검사



                    if (input == false || num < 1 || num > 9) 
                    {                        
                        Console.WriteLine("1 ~ 9를 입력하여 주십시요");
                        Thread.Sleep(1000);
                    }

                    else if (input == true)
                    {
                        int index = num - 1;    //보드판 배열 인덱스
                        if (board.board[index] == 'X' || board.board[index] == 'O') 
                        {
                            Console.WriteLine("이미 선택된 칸입니다");
                            Thread.Sleep(1000);
                        }
                        else
                        {
                            player.PlayerPick(board, num);
                            if (player.PlayerWin(board,'O'))
                            {
                                board.CreateBoard();
                                Console.WriteLine("승리하셨습니다");
                                break;
                            }
                            computer.ComputerPick(board);
                        }
                    }
                    
                    
                    
                }

            }



        }
    }
}
