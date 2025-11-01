namespace Maze2D
{
    public class Player
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Player(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public class NPC
    {
        public int X { get; set; }
        public int Y { get; set; }

        public NPC(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}