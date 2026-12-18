using Model.Services;
using System;

namespace Model.Interfaces
{
    /// <summary>
    /// Игровые тики и начисление дохода за тик.
    /// </summary>
    public interface ITick
    {
        /// <summary>
        /// Доход за один тик с учётом текущего уровня престижа.
        /// </summary>
        int GoldPerTick { get; }

        /// <summary>
        /// Подписывает обработчики на событие тика таймера.
        /// </summary>
        /// <param name="handlers">Массив обработчиков событий.</param>
        void SubscribeToTick(params Action[] handlers);

        /// <summary>
        /// Начисление монет за тик.
        /// </summary>
        void GoldTickAdd();

        /// <summary>
        /// Пересчитывает общую доходность юнитов и обновляет <see cref="GoldPerTick"/>.
        /// </summary>
        void CalculateTotalYield();
        /// <summary>
        /// Получает долю прогресса тика.
        /// </summary>
        /// <returns>Доля прогресса тика</returns>
        double GetProgressFraction();
    }
}

