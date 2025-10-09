using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class Computer
    {        
        public void ComputerPick(Board board)
        {
            Random random = new Random();   //랜덤객체생성
            int randomNumber = random.Next(1, 10); //1~9 숫자뽑기

            while (board.board[randomNumber - 1] == 'X' || board.board[randomNumber - 1] == 'O')
            {
                randomNumber = random.Next(1, 10);  //다시 뽑기
            }

            board.board[randomNumber - 1] = 'X';

        }

    }
}
