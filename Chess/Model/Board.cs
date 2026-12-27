using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chess.Enums;
using Chess.Rules;

namespace Chess.Model
{
	class Board
	{
		// finn ut av hva faen boksene betyr
		public Piece?[,] Squares { get; } = new Piece?[8, 8];

		public void SetUp()
		{
			PieceType[] backRank =
			{
		PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
		PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
	};

			for (int col = 0; col < 8; col++)
			{
				Squares[0, col] = new Piece { Type = backRank[col], Colour = PieceColour.White };
				Squares[1, col] = new Piece { Type = PieceType.Pawn, Colour = PieceColour.White };
				Squares[6, col] = new Piece { Type = PieceType.Pawn, Colour = PieceColour.Black };
				Squares[7, col] = new Piece { Type = backRank[col], Colour = PieceColour.Black };
			}
		}


		public bool Move(int fromRow, int fromCol, int toRow, int toCol, PieceColour turn)
		{
			Piece? piece = Squares[fromRow, fromCol];

			// You can only move your own piece
			if (piece == null || piece.Colour != turn)
				return false;

			// You can't capture your own piece
			if (Squares[toRow, toCol]?.Colour == turn)
				return false;
			if (!Movement.IsLegal(this, fromRow, fromCol, toRow, toCol))
				return false;
			Squares[toRow, toCol] = piece;
			Squares[fromRow, fromCol] = null;
			return true;
		}
	}
}
