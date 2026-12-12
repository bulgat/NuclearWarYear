using Assets.Scripts.Model.createCommand;
using Assets.Scripts.Model.param;
using System.Collections.Generic;

namespace Assets.Scripts.Model.AiTurn
{
    /// <summary>
    /// Формирует ход (команду) для одного лидера-ИИ: определяет действие,
    /// выбирает цель, разыгрывает случайное событие-«фортуну» и делегирует
    /// построение итогового списка команд <see cref="ActionCommandHelper"/>.
    /// </summary>
    public class CreateCommandLider
    {
        public List<CommandLider> GetCommandOneLiderList(
            CountryLider lider,
            List<CountryLider> CountryLiderList,
            List<CityModel> TownList,
            CountryLider flagPlayer,
            int CountYear,
            MainModel mainModel,
            int energyBudget = int.MaxValue)
        {
            CityModel myCity = lider.GetFirstCityHelper();

            IncidentAttack incidentAttack = ResolveIncidentAttack(lider, CountYear, mainModel);
            GlobalParam.TypeEvent actionNameCommand = ResolveActionName(lider, flagPlayer, incidentAttack);

            CountryLider fiendLider1 = lider._RelationFeind.GetHighlyHatredLiderRandom();

            // Живых врагов не осталось — игра окончена, ход формировать не из чего.
            if (fiendLider1 == null)
            {
                return new List<CommandLider>();
            }

            TargetCityModel targetCityModel = BuildTargetCityModel(
                CountryLiderList,
                TownList,
                lider,
                fiendLider1,
                myCity);

            bool isEnemyLider = lider.FlagId != flagPlayer.FlagId;
            if (isEnemyLider)
            {
                lider.SetTargetCity(targetCityModel);
            }

            // Счастливая карта!
            CommandLider commandLiderFortune = new CreateFortune().FortuneEvent(
                isEnemyLider, lider, CountYear);

            CommandLider commandLider = new CommandLider(
                actionNameCommand,
                fiendLider1,
                CountYear,
                targetCityModel,
                lider,
                incidentAttack?.SecondIncident);

            return new ActionCommandHelper().CreateAction(
                CountryLiderList,
                TownList,
                flagPlayer.FlagId,
                commandLider,
                lider,
                CountYear,
                fiendLider1,
                commandLiderFortune,
                energyBudget);
        }

        /// <summary>
        /// Пытается восстановить атакующее событие из прошлых команд лидера.
        /// Возвращает <c>null</c>, если разбирать нечего.
        /// </summary>
        private IncidentAttack ResolveIncidentAttack(
            CountryLider lider,
            int CountYear,
            MainModel mainModel)
        {
            if (lider.ReleaseCommandList == null)
            {
                return null;
            }

            return new ChangeIncident().MutationIncidentCommand(
                lider,
                GlobalParam.TypeEvent.None,
                CountYear,
                mainModel);
        }

        /// <summary>
        /// Определяет действие хода: приоритет у события из прошлых команд,
        /// иначе — случайное действие для врага или пропаганда для игрока.
        /// </summary>
        private GlobalParam.TypeEvent ResolveActionName(
            CountryLider lider,
            CountryLider flagPlayer,
            IncidentAttack incidentAttack)
        {
            if (incidentAttack != null)
            {
                return incidentAttack.TypeEvent;
            }

            return lider.FlagId != flagPlayer.FlagId
                ? new RandomActionCommand().GetRandomActionCommand()
                : GlobalParam.TypeEvent.Propaganda;
        }

        /// <summary>
        /// Выбирает город-цель, отмечает его в центральном здании врага
        /// и возвращает модель цели для дальнейшей обработки.
        /// </summary>
        private TargetCityModel BuildTargetCityModel(
            List<CountryLider> CountryLiderList,
            List<CityModel> TownList,
            CountryLider lider,
            CountryLider fiendLider,
            CityModel myCity)
        {
            TargetHelper targetHelper = new TargetHelper();

            CityModel targetTownCity = targetHelper.GetRandomCity(
                TownList,
                lider,
                fiendLider.FlagId,
                true);

            targetHelper.SetTargetBuilding(
                CountryLiderList,
                fiendLider,
                true,
                myCity,
                targetTownCity);

            return new TargetCityModel(targetTownCity, myCity, fiendLider);
        }
    }
}
