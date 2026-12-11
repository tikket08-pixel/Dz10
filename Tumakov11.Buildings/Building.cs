using System;

namespace Tumakov11.Buildings
{
    public class Building
    {
        private static long _nextUniqueNumber = 1;

        private string _uniqueNumber;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public string UniqueNumber
        {
            get { return _uniqueNumber; }
        }

        public double Height
        {
            get { return _height; }
        }

        public int Floors
        {
            get { return _floors; }
        }

        public int Apartments
        {
            get { return _apartments; }
        }

        public int Entrances
        {
            get { return _entrances; }
        }

        public double AverageApartmentHeight
        {
            get { return _height / _floors; }
        }

        public int ApartmentsPerEntrance
        {
            get { return _apartments / _entrances; }
        }

        internal Building() : this(10.0, 1, 1, 1)
        {
        }

        internal Building(double height, int floors, int apartments, int entrances)
        {
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException("height", "Высота здания должна быть положительной.");
            }

            if (floors <= 0)
            {
                throw new ArgumentOutOfRangeException("floors", "Количество этажей должно быть положительным.");
            }

            if (apartments <= 0)
            {
                throw new ArgumentOutOfRangeException("apartments", "Количество квартир должно быть положительным.");
            }

            if (entrances <= 0)
            {
                throw new ArgumentOutOfRangeException("entrances", "Количество подъездов должно быть положительным.");
            }

            _uniqueNumber = "B-" + (_nextUniqueNumber++).ToString("D4");
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        public override string ToString()
        {
            return "Здание №" + _uniqueNumber + " | Высота: " + _height + " м | Этажей: " + _floors +
                   " | Квартир: " + _apartments + " | Подъездов: " + _entrances;
        }
    }
}
