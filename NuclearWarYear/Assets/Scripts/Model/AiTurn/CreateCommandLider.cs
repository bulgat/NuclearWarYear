using Assets.Scripts.Model.createCommand;
using Assets.Scripts.Model.param;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts.Model.AiTurn
{
    /// <summary>
    /// Формирует ход (команду) для одного лидера-ИИ: определяет действие,
    /// выбирает цель, разыгрывает случайное событие-«фортуну» и делегирует
    /// построение итогового списка команд <see cref="ActionCommandHelper"/>.
    /// </summary>
    public class CreateCommandLider
    {
        /// <summary>
        /// Формирует одну команду для лидера (используется, в том числе, для
        /// автоматического хода игрока). Запас энергии ограничивает лишь выбор карты.
        /// </summary>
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
                //actionNameCommand,
                new DictionaryEssence().BuildIncident(actionNameCommand, CountYear),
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
        /// Формирует полный ход лидера-ИИ: сначала обычное действие (реакция на
        /// прошлый ход или случайный выбор), затем разыгрывает платные карты оружия
        /// одну за другой, пока хватает запаса энергии <see cref="CountryLider.EnergyCard"/>.
        /// </summary>
        public List<CommandLider> GetCommandAiTurnList(
            CountryLider lider,
            List<CountryLider> CountryLiderList,
            List<CityModel> TownList,
            CountryLider flagPlayer,
            int CountYear,
            MainModel mainModel)
        {
            List<CommandLider> turnCommands = new List<CommandLider>();

            CityModel myCity = lider.GetFirstCityHelper();

            IncidentAttack incidentAttack = ResolveIncidentAttack(lider, CountYear, mainModel);
            GlobalParam.TypeEvent actionNameCommand = ResolveActionName(lider, flagPlayer, incidentAttack);

            CountryLider fiendLider1 = lider._RelationFeind.GetHighlyHatredLiderRandom();

            // Живых врагов не осталось — игра окончена, ход формировать не из чего.
            if (fiendLider1 == null)
            {
                return turnCommands;
            }

            TargetCityModel targetCityModel = BuildTargetCityModel(
                CountryLiderList,
                TownList,
                lider,
                fiendLider1,
                myCity);

            lider.SetTargetCity(targetCityModel);

            int remainingEnergy = lider.EnergyCard;
            List<Incident> usedWeapons = new List<Incident>();

            // Основное действие хода — как и раньше (одна карта).
            CommandLider mainCommand = new CommandLider(
                //actionNameCommand,
                new DictionaryEssence().BuildIncident(actionNameCommand, CountYear),
                fiendLider1,
                CountYear,
                targetCityModel,
                lider,
                incidentAttack?.SecondIncident);

            List<CommandLider> mainCommands = new ActionCommandHelper().CreateAction(
                CountryLiderList,
                TownList,
                flagPlayer.FlagId,
                mainCommand,
                lider,
                CountYear,
                fiendLider1,
                null,
                remainingEnergy);

            turnCommands.AddRange(mainCommands);

            // Если основное действие уже разыграло платную карту — учитываем её.
            Incident mainWeapon = FindPlayedWeapon(lider, mainCommands, usedWeapons);
            if (mainWeapon != null)
            {
                usedWeapons.Add(mainWeapon);
                remainingEnergy -= mainWeapon.Cost;
            }

            // Дополнительные платные карты — пока хватает энергии.
            while (true)
            {
                Incident weapon = lider.GetBestAffordableWeapon(remainingEnergy, usedWeapons);
                if (weapon == null)
                {
                    break;
                }

                turnCommands.Add(CreateAiWeaponCommand(
                    weapon,
                    lider,
                    fiendLider1,
                    targetCityModel,
                    CountYear,
                    TownList,
                    CountryLiderList));

                usedWeapons.Add(weapon);
                remainingEnergy -= weapon.Cost;
            }

            // Счастливая карта — одна на ход.
            CommandLider commandLiderFortune = new CreateFortune().FortuneEvent(true, lider, CountYear);
            if (commandLiderFortune != null)
            {
                turnCommands.Add(commandLiderFortune);
            }

            return turnCommands;
        }

        /// <summary>
        /// Находит карту оружия, израсходованную командой (по имени разыгранной карты),
        /// исключая уже учтённые. Возвращает <c>null</c>, если команда не тратила оружие.
        /// </summary>
        private Incident FindPlayedWeapon(
            CountryLider lider,
            List<CommandLider> commands,
            List<Incident> usedWeapons)
        {
            foreach (CommandLider command in commands)
            {
                GlobalParam.TypeEvent playedName = command.GetPlayedCardName();
                Incident weapon = lider.WeaponList.FirstOrDefault(
                    a => a.GetName() == playedName && !usedWeapons.Contains(a));
                if (weapon != null)
                {
                    return weapon;
                }
            }

            return null;
        }

        /// <summary>
        /// Строит команду ИИ для конкретной карты оружия (тип берётся у самой карты).
        /// </summary>
        private CommandLider CreateAiWeaponCommand(
            Incident weapon,
            CountryLider lider,
            CountryLider fiendLider1,
            TargetCityModel targetCityModel,
            int CountYear,
            List<CityModel> TownList,
            List<CountryLider> CountryLiderList)
        {
            CommandLider commandLider = new CommandLider(
                //weapon.GetTypeWeapon(),
                new DictionaryEssence().BuildIncident(weapon.GetTypeWeapon(), CountYear),
                fiendLider1,
                CountYear,
                targetCityModel,
                lider);

            commandLider.SetTargetLider(fiendLider1);

            new SwichFullCommand().TreatmentCommand(
                commandLider,
                lider,
                true,
                TownList,
                CountryLiderList,
                lider);

            // Разыгрывается именно выбранная карта оружия, а не «лучшая доступная».
            commandLider.SetNameCommand(weapon.GetName());
            commandLider.SetTargetLider(
                CountryLiderList.FirstOrDefault(a => a.FlagId == targetCityModel.TargetCity.FlagId));

            return commandLider;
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
