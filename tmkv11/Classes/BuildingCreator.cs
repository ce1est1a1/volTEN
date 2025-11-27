using System.Collections;

namespace Tumakov.Classes
{
    public class BuildingCreator
    {
        // Статическая хеш-таблица
        private static Hashtable buildings = new Hashtable();

        // Закрытый конструктор (нельзя создать экземпляр фабрики)
        private BuildingCreator() { }

        // Статический метод создания
        public static Building CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building newBuilding = new Building(height, floors, apartments, entrances);
            buildings.Add(newBuilding.GetId(), newBuilding);
            return newBuilding;
        }

        public static void RemoveBuilding(int id)
        {
            if (buildings.ContainsKey(id))
            {
                buildings.Remove(id);
            }
        }
    }
}
