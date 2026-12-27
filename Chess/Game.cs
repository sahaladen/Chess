using Chess.Enums;
using Chess.Model;
using Chess.UI;

namespace Chess
{
	internal class Game
	{
		private readonly Board board = new Board();
		private readonly BoardPrinter printer = new BoardPrinter();
		private PieceColour turn = PieceColour.White;

		public void Run()
		{
			board.SetUp();
			string message = "";

			while (true)
			{
				Console.Clear();
				printer.Print(board);
				Console.WriteLine(message);
				Console.Write($"{turn} to move (e.g. e2 e4, or quit): ");

				string input = (Console.ReadLine() ?? "").Trim().ToLower();
				if (input == "quit")
					break;

				message = TryMove(input);
			}
		}

		// Returns an error message, or an empty string if the move worked
		private string TryMove(string input)
		{
			string[] parts = input.Split(' ');
			if (parts.Length != 2 || !IsSquare(parts[0]) || !IsSquare(parts[1]))
				return "Write a move like: e2 e4";

			// 'a' becomes column 0, '1' becomes row 0
			bool moved = board.Move(
				parts[0][1] - '1', parts[0][0] - 'a',
				parts[1][1] - '1', parts[1][0] - 'a',
				turn);

			if (!moved)
				return "You can't make that move.";

			turn = turn == PieceColour.White ? PieceColour.Black : PieceColour.White;
			return "";
		}

		private static bool IsSquare(string s)
		{
			return s.Length == 2
				&& s[0] >= 'a' && s[0] <= 'h'
				&& s[1] >= '1' && s[1] <= '8';
		}
	}
}