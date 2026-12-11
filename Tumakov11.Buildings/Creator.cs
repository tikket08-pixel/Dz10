using System.Collections;

namespace Tumakov11.Buildings;

/// <summary>
/// Фабрика объектов <see cref="Building"/> (домашнее задание 11.1).
/// Все методы статические, конструктор закрытый, объекты хранятся
/// в хеш-таблице по уникальному номеру здания.
/// </summary>
public class Creator
{
    private static readonly Hashtable _buildings = new();

    private Creator()
    {
    }

    /// <summary>Создаёт здание с параметрами по умолчанию.</summary>
    public static Building CreateBuild()
    {
        var building = new Building();
        _buildings.Add(building.UniqueNumber, building);
        return building;
    }

    /// <summary>Создаёт здание с заданными параметрами.</summary>
    public static Building CreateBuild(double height, int floors, int apartments, int entrances)
    {
        var building = new Building(height, floors, apartments, entrances);
        _buildings.Add(building.UniqueNumber, building);
        return building;
    }

    public static Building? GetBuild(string uniqueNumber)
    {
        return _buildings[uniqueNumber] as Building;
    }

    /// <summary>Удаляет здание из хеш-таблицы по уникальному номеру.</summary>
    public static bool RemoveBuild(string uniqueNumber)
    {
        if (!_buildings.ContainsKey(uniqueNumber))
        {
            return false;
        }

        _buildings.Remove(uniqueNumber);
        return true;
    }

    public static int Count => _buildings.Count;
}
