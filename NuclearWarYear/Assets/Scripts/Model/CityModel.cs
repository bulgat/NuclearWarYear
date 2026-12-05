using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CityModel 
{
    public int FlagId { private set;  get; }
    private int _population;
    private int _futurePopulation;
    private int Id;
    public int CountryId { get; }
    public string Name { private set; get; } = "Tok";
    public CityModel(int countryId, int id, string name) {
        this.CountryId = countryId;
        _population = 40;
        _futurePopulation = _population;
        this.Id = id;
        this.Name = name;
    }
 
    public int GetId()
    {
        return this.Id;
    }
    public void SetFlagId(int value) {
        FlagId = value;
    }
    public int GetPopulation()
    {
        return _population;
    }
    public void SetFuturePopulation(int FuturePopulation)
    {
        _futurePopulation = FuturePopulation;

    }
    public void SetPresentlyPopulation()
    {
        _population = _futurePopulation;

    }
}
