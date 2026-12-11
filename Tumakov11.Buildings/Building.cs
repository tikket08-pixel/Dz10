namespace Tumakov11.Buildings;

/// <summary>
/// Здание из домашнего задания 7.1: уникальный номер, высота, этажность,
/// количество квартир и подъездов.
/// </summary>
public class Building
{
    private static long _nextUniqueNumber = 1;

    private readonly string _uniqueNumber;
    private readonly double _height;
    private readonly int _floors;
    private readonly int _apartments;
    private readonly int _entrances;

    public string UniqueNumber => _uniqueNumber;
    public double Height => _height;
    public int Floors => _floors;
    public int Apartments => _apartments;
    public int Entrances => _entrances;

    internal Building()
        : this(10.0, 1, 1, 1)
    {
    }

    internal Building(double height, int floors, int apartments, int entrances)
    {
        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Высота здания должна быть положительной.");
        }

        if (floors <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(floors), "Количество этажей должно быть положительным.");
        }

        if (apartments <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(apartments), "Количество квартир должно быть положительным.");
        }

        if (entrances <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(entrances), "Количество подъездов должно быть положительным.");
        }

        _uniqueNumber = $"B-{_nextUniqueNumber++:D4}";
        _height = height;
        _floors = floors;
        _apartments = apartments;
        _entrances = entrances;
    }

    public double AverageApartmentHeight => _height / _floors;
    public int ApartmentsPerEntrance => _apartments / _entrances;

    public override string ToString()
    {
        return $"Здание №{_uniqueNumber} | Высота: {_height} м | Этажей: {_floors} | " +
               $"Квартир: {_apartments} | Подъездов: {_entrances}";
    }
}
