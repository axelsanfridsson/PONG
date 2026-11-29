Table tabl1 = new Table(30, 50);
tabl1.Render();
InputController controller1 = new InputController(ConsoleKey.W, ConsoleKey.S);
InputController controller2 = new InputController(ConsoleKey.O, ConsoleKey.L);
Paddle paddle1 = new Paddle(tabl1, 0, new int[5], controller1);
Paddle paddle2 = new Paddle(tabl1, tabl1.width - 1, new int[5], controller2);
Ball bollen = new Ball(tabl1, paddle1, paddle2 );
IEntity[] entities = { bollen, paddle1, paddle2 };
Score score = new Score();

Game game = new Game(entities, tabl1, score, bollen);

game.Run();