using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Model.param;
using UnityEngine;

public class CheckVictory 
{
   private bool _endGame;
   public static bool VictoryRating {  get; private set; }
   public static bool PlayerWin { get; private set; }

   public CheckVictory(List<CountryLider> CountryLiderList,List<CityModel> TownList) {
		
		//count
		foreach(CountryLider lider in CountryLiderList){
			List<CityModel> targetCityList = new CityHelperList().GetListCityFlagId(TownList,lider.FlagId,true);
			int population =0;
			foreach(CityModel city in targetCityList){
				population+=city.GetPopulation();
			}
			
			if(population ==0){
				lider.SetDead();
			}
			
		}
		List<CountryLider> CountryLiveLider = new LiveLider().GetLiveLider(CountryLiderList,false);
		if(CountryLiveLider.Count<=1){
			CountryLider liveLider = null;

            if (CountryLiveLider.Count==1){
                liveLider = CountryLiveLider[0];
			}
			if (liveLider != null)
			{
				if (liveLider.Id == GlobalParam.PlayerLiderId)
				{
					PlayerWin = true;
				}
			}
            _endGame = true;
			return;
		}
		if (CountryLiderList.Any(a => a.Rating >= 100))
		{
            _endGame = true;
            VictoryRating = true;
			if (CountryLiderList.FirstOrDefault(a=>a.Id == GlobalParam.PlayerLiderId).Rating>=100)
			{
				PlayerWin = true;
            }
        }
	}
	public bool GetEndGame()
    {
		return _endGame;

	} 
	
}
