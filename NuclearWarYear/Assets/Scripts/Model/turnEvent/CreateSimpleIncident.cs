using Assets.Scripts.Model.param;
using Assets.Scripts.Model.weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Model.turnEvent
{
    public class CreateSimpleIncident
    {
        public string CreateMessageIncident(
            TurnEventExecute turnEventExecute,
            CountryLider lider,
            ref Incident incident,
            int CountYear,
            CountryLider enemylider,
            List<CityModel> TownList,
            MainModel mainModel)
        {
            string message = "";

            if (turnEventExecute.RemoveDefenceWeapon ||
                turnEventExecute.Airport)
            {
                if (turnEventExecute.Airport)
                {
                    message = lider.SetEventTotalMessageTurn(mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetMessage(),
                        mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetName());
                }
                else
                {
                    message = lider.SetEventTotalMessageTurn(mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetMessage(), mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetName());
                    lider.RemoveDefenceWeapon();
                }
                incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                incident.SetPopulationEvent(new StateAttackPopulation(message, incident.GetDamage(), null, enemylider));
                lider.SetCommandRealise(incident);
            }
            // TODE: нужен рандом по настроению.
            CityModel cityFiend = new UtilModelCity().GetFiendCity(TownList, lider);
            
            CityModel myCity = new UtilModelCity().GetCityModel(TownList, lider);

            // Если случайный город не найден (пустой список городов), берём первый доступный,
            // чтобы в сообщениях всегда подставлялись названия городов, а не сырой шаблон {0}/{1}.
            if (cityFiend == null)
            {
                cityFiend = TownList.FirstOrDefault(a => a.FlagId != lider.FlagId && a.GetPopulation() > 0);
            }
            if (myCity == null)
            {
                myCity = TownList.FirstOrDefault(a => a.FlagId == lider.FlagId && a.GetPopulation() > 0);
            }

            string report = incident.GetMessage() + incident.GetDamage();


            mainModel.GetCommandLider(CountYear, lider).LiderFiend._RelationFeind.SetNegativeMood(lider.FlagId, turnEventExecute.NegativeMood);

            if (turnEventExecute.MessageSecond != null)
            {
                report += turnEventExecute.MessageSecond + mainModel.GetCommandLider(CountYear, lider).LiderFiend.Name;

            }
            if (turnEventExecute.Ammunition)
            {
                lider.AddMissle(mainModel.GetCommandLider(CountYear, lider).GetMissle());

                if (mainModel.GetCommandLider(CountYear, lider)._reportProducedWeaponList != null)
                {
                    List<string> reportProducedWeaponList = mainModel.GetCommandLider(CountYear, lider)._reportProducedWeaponList;
                    report = string.Join(", ", reportProducedWeaponList.ToArray());
                }
            }
            
            switch (incident.Name)
            {
                case GlobalParam.TypeEvent.Missle:
                    message = lider.SetEventTotalMessageTurn(mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetMessage(),
                        mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetName());                   
                    incident.SetReleaseMessage( turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateAttackPopulation(message, incident.GetDamage(), null, enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.AttackMissle:

                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateAttackPopulation(message, incident.SecondIncident.Damage, cityFiend, enemylider));
                    lider.SetCommandRealise(incident);
                    mainModel._gameParam.AddRain(cityFiend);
                    break;
                case GlobalParam.TypeEvent.Bomber:
                    message = lider.SetEventTotalMessageTurn(mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetMessage(),
                        mainModel.GetCommandLider(CountYear, lider).IncidentCommand.GetName());
                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateAttackPopulation(message, incident.GetDamage(), null, enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.AttackBomber:

                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateAttackPopulation(message, incident.SecondIncident.GetDamage(), cityFiend, enemylider));
                    lider.SetCommandRealise(incident);
                    mainModel._gameParam.AddRain(cityFiend);
                    break;
                case GlobalParam.TypeEvent.Propaganda:
                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(message, -incident.GetDamage(),
                        myCity,
                        cityFiend,
                        enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.Build:
                    incident.SetReleaseMessage( turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(message, incident.GetDamage(),
                         myCity,
                         cityFiend,
                         enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.Ufo:
                    incident.SetReleaseMessage( turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(message,
                        incident.GetDamage(),
                         myCity,
                         cityFiend,
                         enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.Baby:
                    incident.SetReleaseMessage( turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(message, incident.GetDamage(),
                        myCity,
                        cityFiend,
                        enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.RocketRich:
                    incident.SetReleaseMessage( turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(message,
                        incident.GetDamage(),
                         myCity,
                         cityFiend,
                         enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.CrazyCow:
                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(
                        new StateAddPopulation(message,
                        incident.GetDamage(),
                         myCity,
                         cityFiend,
                         enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.Defectors:
        
                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(
                        message, 
                        incident.GetDamage(),
                        myCity,
                        cityFiend,
                        enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.Rain:
                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateDragPopulation(message, incident.GetDamage(),
                        myCity,
                        cityFiend,
                        enemylider));
                    lider.SetCommandRealise(incident);
                    break;
                case GlobalParam.TypeEvent.Credit:
                    incident.SetReleaseMessage(turnEventExecute.ShowFiend);
                    incident.SetPopulationEvent(new StateAddPopulation(message, incident.GetDamage(),
                        myCity, cityFiend, enemylider));
                    // Кредит выдаёт карты, приложенные к команде в MainModel.SetCreditPlayer.
                    lider.AddMissle(mainModel.GetCommandLider(CountYear, lider).GetMissle());
                    lider.SetCommandRealise(incident);
                    break;
                default:
                    break;
            }

            message = lider.SetEventTotalMessageTurn(report, incident.Name);

            return message;
        }
    }
}
