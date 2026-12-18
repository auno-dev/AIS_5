using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model.Services
{
    internal class ProgressionService
    {
        private const int MaxPrestigeLevel = 3;
        private static readonly int[] PrestigeMultipliers = { 1, 3, 10, 30 };
        private static readonly int[] PrestigeIncomeRequirements = { 20000, 60000, 180000 };
        /// <summary>
        /// Текущий уровень престижа.
        /// </summary>
        public int PrestigeLevel { get; private set; } = 0;
        /// <summary>
        /// Возвращает размер доходности, требуемый для престижа
        /// </summary>
        public int PrestigeIncomeRequirement
        {
            get
            {
                if (PrestigeLevel < PrestigeIncomeRequirements.Length)
                {
                    return PrestigeIncomeRequirements[PrestigeLevel];
                }
                return int.MaxValue;
            }
        }
        /// <summary>
        /// Множитель дохода для текущего уровня престижа.
        /// </summary>
        public int IncomeMultiplier => PrestigeMultipliers[PrestigeLevel];
        /// <summary>
        /// Возвращает, достигнут ли максимальный престиж
        /// </summary>
        public bool IsMaxPrestige
        {
            get
            {
                if (PrestigeLevel >= MaxPrestigeLevel)
                {
                    return true;
                }
                return false;
            }
        } 
        
        /// <summary>
        /// Возвращает может ли быть повышен престиж
        /// </summary>
        /// <param name="goldPerTick">Доход игрока за один тик с учётом престижа.</param>
        /// <returns>true, если доход достаточен и следующий уровень престижа доступен, иначе false.</returns>
        public bool CanPrestige(int goldPerTick)
        {
            if (PrestigeLevel >= MaxPrestigeLevel)
            {
                return false;
            }
            if (goldPerTick < PrestigeIncomeRequirement)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// Устанавливает уровень престижа, если он в допустимом диапазоне.
        /// </summary>
        /// <param name="level">Уровень престижа</param>
        /// <exception cref="ArgumentOutOfRangeException">Ошибка диапазона</exception>
        public void SetPrestigeLevel(int level)
        {
            if (level < 0 || level > MaxPrestigeLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), $"Уровень престижа должен быть в диапазоне от 0 до {MaxPrestigeLevel}.");
            }
            PrestigeLevel = level;
        }
        /// <summary>
        /// Повышает уровень престижа, если выполнены условия.
        /// </summary>
        /// <param name="goldPerTick">Доходность в тике</param>
        /// <returns>True, если престиж успешно повышен; иначе False.</returns>
        public bool TryPrestige(int goldPerTick)
        {
            if (!CanPrestige(goldPerTick)) return false;

            if (PrestigeLevel < MaxPrestigeLevel)
            {
                PrestigeLevel++;
                return true;
            }
            return false;
        }
    }
}
