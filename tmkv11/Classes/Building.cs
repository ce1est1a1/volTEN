namespace Tumakov.Classes
{
    public class Building
    {
        private int buildingId;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        private static int lastId = 0;

        // Конструктор internal, чтобы создавать только через Creator
        internal Building(double h, int f, int a, int e)
        {
            lastId = lastId + 1;
            this.buildingId = lastId;
            this.height = h;
            this.floors = f;
            this.apartments = a;
            this.entrances = e;
        }

        public int GetId()
        {
            return this.buildingId;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Здание ID: " + this.buildingId);
            Console.WriteLine("Высота: " + this.height);
        }
    }
}
