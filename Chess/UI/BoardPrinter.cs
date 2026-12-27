using Chess.Enums;
using Chess.Model;

namespace Chess.UI
{
	class BoardPrinter
	{
		public void Print(Board board)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;

			for (int row = 7; row >= 0; row--)
			{
				Console.Write($"{row + 1} ");
				for (int col = 0; col < 8; col++)
				{
					Piece? piece = board.Squares[row, col];

					Console.BackgroundColor = (row + col) % 2 == 0
						? ConsoleColor.DarkGray
						: ConsoleColor.DarkYellow;

					Console.ForegroundColor = piece?.Colour == PieceColour.White
						? ConsoleColor.White
						: ConsoleColor.Black;

					Console.Write($" {GetSymbol(piece)} ");
				}
				Console.ResetColor();
				Console.WriteLine();
			}
			Console.WriteLine("   a  b  c  d  e  f  g  h");
		}

		private string GetSymbol(Piece? piece)
		{
			return piece?.Type switch
			{
				PieceType.Pawn => "♙",
				PieceType.Knight => "♞",
				PieceType.Bishop => "♝",
				PieceType.Rook => "♜",
				PieceType.Queen => "♛",
				PieceType.King => "♚",
				_ => " "
			};
		}
	}
}