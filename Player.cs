using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    class Player
    {
        public void PlayerPick(Board board, int num)
        {
            board.board[num - 1] = 'O';
        }
        public bool PlayerWin(Board board,char checkChar)
        {
            // 가로
            if (board.board[0] == checkChar && board.board[1] == checkChar && board.board[2] == checkChar)
            {
                return true;
            }
            else if (board.board[3] == checkChar && board.board[4] == checkChar && board.board[5] == checkChar)
            {
                return true;
            }
            else if (board.board[6] == checkChar && board.board[7] == checkChar && board.board[8] == checkChar)
            {
                return true;
            }
            // 세로
            else if (board.board[0] == checkChar && board.board[3] == checkChar && board.board[6] == checkChar)
            {
                return true;
            }
            else if (board.board[1] == checkChar && board.board[4] == checkChar && board.board[7] == checkChar)
            {
                return true;
            }
            else if (board.board[2] == checkChar && board.board[5] == checkChar && board.board[8] == checkChar)
            {
                return true;
            }

            // 대각선
            else if (board.board[0] == checkChar && board.board[4] == checkChar && board.board[8] == checkChar)
            {
                return true;
            }
            else if (board.board[2] == checkChar && board.board[4] == checkChar && board.board[6] == checkChar)
            {
                return true;
            }

            return false;
        }
    }
}
