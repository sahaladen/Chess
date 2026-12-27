using Chess.Enums;
using Chess.Model;

namespace Chess.Rules
{
	static class Movement
	{
		public static bool IsLegal(Board board, int fromRow, int fromCol, int toRow, int toCol)
		{
			Piece? piece = board.Squares[fromRow, fromCol];
			if (piece == null)
				return false;

			int dRow = toRow - fromRow;
			int dCol = toCol - fromCol;
			int rows = Math.Abs(dRow);
			int cols = Math.Abs(dCol);

			bool straight = dRow == 0 || dCol == 0;
			bool diagonal = rows == cols;

			return piece.Type switch
			{
				PieceType.Knight => (rows == 2 && cols == 1) || (rows == 1 && cols == 2),
				PieceType.King => rows <= 1 && cols <= 1,
				PieceType.Rook => straight && PathIsClear(board, fromRow, fromCol, toRow, toCol),
				PieceType.Bishop => diagonal && PathIsClear(board, fromRow, fromCol, toRow, toCol),
				PieceType.Queen => (straight || diagonal) && PathIsClear(board, fromRow, fromCol, toRow, toCol),
				PieceType.Pawn => IsLegalPawnMove(board, piece.Colour, fromRow, fromCol, toRow, toCol),
				_ => false
			};
		}

		private static bool IsLegalPawnMove(Board board, PieceColour colour, int fromRow, int fromCol, int toRow, int toCol)
		{
			int direction = colour == PieceColour.White ? 1 : -1;
			int startRow = colour == PieceColour.White ? 1 : 6;
			int dRow = toRow - fromRow;
			bool empty = board.Squares[toRow, toCol] == null;

			// Capture: one step diagonally
			if (Math.Abs(toCol - fromCol) == 1)
				return dRow == direction && !empty;

			// Otherwise straight ahead onto an empty square
			if (toCol != fromCol || !empty)
				return false;

			return dRow == direction
				|| (fromRow == startRow && dRow == 2 * direction
					&& board.Squares[fromRow + direction, fromCol] == null);
		}

		// Checks the squares between start and target
		private static bool PathIsClear(Board board, int fromRow, int fromCol, int toRow, int toCol)
		{
			int rowStep = Math.Sign(toRow - fromRow);
			int colStep = Math.Sign(toCol - fromCol);
			int row = fromRow + rowStep;
			int col = fromCol + colStep;

			while (row != toRow || col != toCol)
			{
				if (board.Squares[row, col] != null)
					return false;

				row += rowStep;
				col += colStep;
			}
			return true;
		}
	}
}