using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Прогрессия игрока: престиж и связанные с ним множители.
    /// </summary>
    public interface IProgressionService
    {
        /// <summary>
        /// Передаёт доход армии за тик до применения множителя, текущий уровень престижа и множитель дохода.
        /// </summary>
        event Action<MainStatsDto> MainStatsInfo;
        /// <summary>
        /// Передаёт текущий уровень престижа, множитель дохода, требуемый доход и сведения о возможности повышения.
        /// </summary>
        event Action<PrestigeDto> PrestigeInfo;

        /// <summary>
        /// Текущий уровень престижа.
        /// </summary>
        int PrestigeLevel { get; }

        /// <summary>
        /// Текущий множитель дохода в зависимости от уровня престижа.
        /// </summary>
        int IncomeMultiplier { get; }

        /// <summary>
        /// Доходность, требуемая для перехода на следующий уровень престижа.
        /// </summary>
        int PrestigeIncomeRequirement { get; }

        /// <summary>
        /// Достигнут ли максимальный уровень престижа.
        /// </summary>
        bool IsMaxPrestige { get; }

        /// <summary>
        /// Можно ли повысить престиж при текущей доходности за тик.
        /// </summary>
        bool CanPrestige { get; }

        /// <summary>
        /// Повышает престиж при выполнении условий.
        /// </summary>
        /// <returns>true, если уровень престижа повышен, иначе false.</returns>
        bool Prestige();
        /// <summary>
        /// Формирует сведения о престиже и условиях его повышения и передаёт их через событие <see cref="PrestigeInfo"/>.
        /// </summary>
        void RequestPrestigeInfo();
        /// <summary>
        /// Формирует статистику для главного окна и передаёт её через событие <see cref="MainStatsInfo"/>.
        /// </summary>
        void RequestMainStats();
    }
}

