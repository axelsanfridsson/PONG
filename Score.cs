public class Score
{
    private int player1Score = 0;
    private int player2Score = 0;

    public void AddPoint(int player)
    {
        if (player == 1)
        {
            player1Score++;
        }
        else if (player == 2)
        {
            player2Score++;
        }
    }

    public void Render()
    {
        Console.SetCursorPosition(0, 0);
        Console.Write($"Player 1: {player1Score} | Player 2: {player2Score}");
    }
}