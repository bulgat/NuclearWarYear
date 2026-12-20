using Assets.Scripts.Model;
using Assets.Scripts.Model.createCommand;
using Assets.Scripts.Model.param;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;
using static UnityEngine.ParticleSystem;
public class ActionCommandHelper
{


    public List<CommandLider> CreateAction(
        List<CountryLider> CountryLiderList,
        List<CityModel> TownList,
        int FlagIdPlayer,
        CommandLider commandLider,
        CountryLider countryLider,
        int Year,
        CountryLider fiendLider1,
        CommandLider commandLiderFortune,
        int energyBudget = int.MaxValue)
    {

        TargetCityModel targetCityModel = countryLider.TargetCitySelectPlayer;
        List<CommandLider> commandLiderList = new List<CommandLider>();

        if (countryLider.FlagId != FlagIdPlayer)
        {
            if (commandLider.GetNameCommand() == GlobalParam.TypeEvent.Defence)
            {
                if (countryLider.GetDefenceWeapon().Count() <= 0)
                {
                    commandLider = new CommandLider(//GlobalParam.TypeEvent.Propaganda,
                        new DictionaryEssence().BuildIncident(GlobalParam.TypeEvent.Propaganda, Year),
                        countryLider._RelationFeind.GetHighlyHatredLiderRandom(),
                        Year, targetCityModel, countryLider);
                }
            }

            AiAddTargetCity(commandLider, fiendLider1);




            new SwichFullCommand().TreatmentCommand(
                commandLider,
                countryLider,
                true,
                TownList,
                CountryLiderList,
                countryLider);


            // ИИ выбирает карту только по доступной энергии: берём самый мощный боеприпас,
            // стоимость которого не превышает запас энергии лидера (energyBudget).
            if (commandLider.GetNameCommand() == GlobalParam.TypeEvent.Missle)
            {
                commandLider.SetNameCommand(GetAffordableCardName(countryLider, GlobalParam.TypeEvent.Missle, energyBudget));
            }
            if (commandLider.GetNameCommand() == GlobalParam.TypeEvent.Bomber)
            {
                commandLider.SetNameCommand(GetAffordableCardName(countryLider, GlobalParam.TypeEvent.Bomber, energyBudget));
            }
            if (commandLider.GetNameCommand() == GlobalParam.TypeEvent.Defence)
            {
                commandLider.SetNameCommand(GetAffordableCardName(countryLider, GlobalParam.TypeEvent.Defence, energyBudget));
            }
        }
        else
        {
            if (commandLider._TargetCity == null)
            {

                AiAddTargetCity(commandLider, fiendLider1);
            }
            new SwichFullCommand().TreatmentCommand(
                commandLider,
                countryLider,
                false,
                TownList,
                CountryLiderList,
                countryLider);
        }





        if (targetCityModel?.TargetCity != null)
        {
            commandLider.SetTargetLider(CountryLiderList.Where(a => a.FlagId == targetCityModel.TargetCity.FlagId).FirstOrDefault());
        }
        else
        {
            // У лидера-цели не осталось живых городов — атаковать некого,
            // превращаем ход в безобидную пропаганду, чтобы не зависнуть.
            commandLider.SetVisibleEventList(GlobalParam.TypeEvent.Propaganda, true);
        }

        commandLiderList.Add(commandLider);
        if (commandLiderFortune != null)
        {

            commandLiderList.Add(commandLiderFortune);
        }

        return commandLiderList;
    }
    private void AiAddTargetCity(CommandLider commandLider, CountryLider enemyLider)
    {
        commandLider.SetTargetLider(enemyLider);
    }

    /// <summary>
    /// Возвращает имя карты выбранного типа, которую ИИ может оплатить из запаса энергии.
    /// Если подходящей карты нет - возвращает нейтральную команду (Propaganda/Build).
    /// </summary>
    private GlobalParam.TypeEvent GetAffordableCardName(CountryLider countryLider, GlobalParam.TypeEvent type, int energyBudget)
    {
        Incident weapon = countryLider.GetBestAffordableWeapon(type, energyBudget);
        if (weapon != null)
        {
            return weapon.GetName();
        }
        return new RandomActionCommand().GetRandomNeutralCommand();
    }


}
