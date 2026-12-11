using System.Collections;

namespace Tumakov11.Buildings
{
    public class Creator
    {
        private static Hashtable _buildings = new Hashtable();

        private Creator()
        {
        }

        public static Building CreateBuild()
        {
            Building building = new Building();
            _buildings.Add(building.UniqueNumber, building);
            return building;
        }

        public static Building CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            _buildings.Add(building.UniqueNumber, building);
            return building;
        }

        public static Building GetBuild(string uniqueNumber)
        {
            return _buildings[uniqueNumber] as Building;
        }

        public static bool RemoveBuild(string uniqueNumber)
        {
            if (!_buildings.ContainsKey(uniqueNumber))
            {
                return false;
            }

            _buildings.Remove(uniqueNumber);
            return true;
        }

        public static int Count
        {
            get { return _buildings.Count; }
        }
    }
}
