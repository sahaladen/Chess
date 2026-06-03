using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Model
{
    class Board
    {
		// finn ut av hva faen boksene betyr
		public Piece?[,] Squares { get; } = new Piece?[8, 8];
	}
}
