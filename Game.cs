public class Game
{
    private IEntity[] entities = [];
    private Table table;
    private Score score;
    private Ball ball;

    public Game(IEntity[] entities, Table table, Score score, Ball ball)
    {
        this.entities = entities;
        this.table = table;
        this.ball = ball;
        this.score = score;
    }

    public void Run()
    {
        while (true)
        {
            foreach (IEntity obj in entities)
            {
                obj.Update();
            }

            int scorer = ball.CheckGoal(table);

            if(scorer != 0)
            {
                score.AddPoint(scorer);
                ball.Reset(table);
            }
            foreach (IEntity obj in entities)
            {
                obj.Render(table);
            }

            score.Render(table);
            Thread.Sleep(50);
        }
    }
}