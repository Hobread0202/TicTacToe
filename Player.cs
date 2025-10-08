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
        public bool PlayerWin(Board board,char xo)
        {
            // 가로 체크
            if (board.board[0] == xo && board.board[1] == xo && board.board[2] == xo) return true;
            if (board.board[3] == xo && board.board[4] == xo && board.board[5] == xo) return true;
            if (board.board[6] == xo && board.board[7] == xo && board.board[8] == xo) return true;

            // 세로 체크
            if (board.board[0] == xo && board.board[3] == xo && board.board[6] == xo) return true;
            if (board.board[1] == xo && board.board[4] == xo && board.board[7] == xo) return true;
            if (board.board[2] == xo && board.board[5] == xo && board.board[8] == xo) return true;

            // 대각선 체크
            if (board.board[0] == xo && board.board[4] == xo && board.board[8] == xo) return true;
            if (board.board[2] == xo && board.board[4] == xo && board.board[6] == xo) return true;

            return false;
        }
    }
}
