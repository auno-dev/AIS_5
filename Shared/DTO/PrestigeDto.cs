using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class PrestigeDto
    {
        /// <summary>
        /// Текущий уровень престижа игрока.
        /// </summary>
        public int Level { get; }
        /// <summary>
        /// Множитель дохода за тик для текущего уровня престижа.
        /// </summary>
        public int IncomeMultiplier { get; }
        /// <summary>
        /// Доход за тик, требуемый для следующего уровня престижа.
        /// </summary>
        public int RequiredIncome { get; }
        /// <summary>
        /// Признак достижения последнего уровня престижа.
        /// </summary>
        public bool IsMaxPrestige { get; }
        /// <summary>
        /// Признак доступности повышения престижа при текущем доходе.
        /// </summary>
        public bool CanPrestige { get; }

        /// <summary>
        /// Сохраняет уровень престижа, множитель и условия перехода на следующий уровень.
        /// </summary>
        /// <param name="level">Текущий уровень престижа игрока.</param>
        /// <param name="incomeMultiplier">Множитель дохода за тик, действующий на текущем уровне престижа.</param>
        /// <param name="requiredIncome">Доход за тик, требуемый для перехода на следующий уровень престижа.</param>
        /// <param name="isMaxPrestige">Признак достижения максимального уровня престижа.</param>
        /// <param name="canPrestige">Признак доступности повышения престижа при текущем доходе.</param>
        public PrestigeDto(int level, int incomeMultiplier, int requiredIncome, bool isMaxPrestige, bool canPrestige)
        {
            Level = level;
            IncomeMultiplier = incomeMultiplier;
            RequiredIncome = requiredIncome;
            IsMaxPrestige = isMaxPrestige;
            CanPrestige = canPrestige;
        }
    }
}
