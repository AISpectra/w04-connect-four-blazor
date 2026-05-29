namespace ConnectFour;

public class GameState
{
    private readonly byte[,] board = new byte[7, 6];

    public enum WinState
    {
        No_Winner = 0,
        Player1_Wins = 1,
        Player2_Wins = 2,
        Tie = 3
    }

    public byte PlayerTurn { get; private set; } = 1;

    public int CurrentTurn { get; private set; } = 0;

    public void ResetBoard()
    {
        Array.Clear(board);
        PlayerTurn = 1;
        CurrentTurn = 0;
    }

    public int PlayPiece(byte column)
    {
        if (column > 6)
        {
            throw new ArgumentException("Invalid column.");
        }

        for (byte row = 0; row < 6; row++)
        {
            if (board[column, row] == 0)
            {
                board[column, row] = PlayerTurn;

                // CSS: drop6 = bottom row, drop1 = top row
                var landingRow = 6 - row;

                CurrentTurn++;

                PlayerTurn = PlayerTurn == 1 ? (byte)2 : (byte)1;

                return landingRow;
            }
        }

        throw new ArgumentException("This column is full.");
    }

    public WinState CheckForWin()
    {
        for (var column = 0; column < 7; column++)
        {
            for (var row = 0; row < 6; row++)
            {
                var player = board[column, row];

                if (player == 0)
                {
                    continue;
                }

                if (CheckDirection(column, row, 1, 0, player) ||
                    CheckDirection(column, row, 0, 1, player) ||
                    CheckDirection(column, row, 1, 1, player) ||
                    CheckDirection(column, row, 1, -1, player))
                {
                    return player == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }
        }

        return CurrentTurn >= 42 ? WinState.Tie : WinState.No_Winner;
    }

    private bool CheckDirection(int startColumn, int startRow, int columnStep, int rowStep, byte player)
    {
        for (var i = 0; i < 4; i++)
        {
            var column = startColumn + i * columnStep;
            var row = startRow + i * rowStep;

            if (column < 0 || column >= 7 || row < 0 || row >= 6)
            {
                return false;
            }

            if (board[column, row] != player)
            {
                return false;
            }
        }

        return true;
    }
}