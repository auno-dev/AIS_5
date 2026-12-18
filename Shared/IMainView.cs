using Shared.DTO;
using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Определяет взаимодействие с главным окном игры для отображения армии и статистики, продажи юнитов и повышения престижа.
    /// </summary>
    public interface IMainView
    {
        /// <summary>
        /// Передаёт запрос на продажу юнита с выбранным идентификатором из армии.
        /// </summary>
        event Action<Guid> SellRequest;
        /// <summary>
        /// Возникает, когда игрок запрашивает повышение престижа.
        /// </summary>
        event Action PrestigeRequest;
        /// <summary>
        /// Запрашивает у презентера текущую долю прошедшего игрового тика для индикатора.
        /// </summary>
        event Action TickProgressRequest;
        /// <summary>
        /// Сообщает игроку об успешной продаже юнита.
        /// </summary>
        void SellSuccess();
        /// <summary>
        /// Обновляет отображаемый состав армии с учётом настроек списка.
        /// </summary>
        /// <param name="units">Записи юнитов армии с доходом и ценой продажи.</param>
        void ShowArmy(IReadOnlyList<ArmyUnitDto> units);
        /// <summary>
        /// Показывает текущий запас золота игрока.
        /// </summary>
        /// <param name="gold">Текущий запас золота игрока.</param>
        void ShowGold(long gold);
        /// <summary>
        /// Отображает суммарный доход армии, уровень престижа и множитель дохода.
        /// </summary>
        /// <param name="stats">Доход армии до применения множителя, уровень престижа и множитель дохода.</param>
        void ShowStats(MainStatsDto stats);
        /// <summary>
        /// Запрашивает подтверждение повышения престижа со сбросом армии и каталога.
        /// </summary>
        /// <returns>true, если игрок подтвердил повышение престижа, иначе false.</returns>
        bool ConfirmPrestige();
        /// <summary>
        /// Показывает игроку сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст сообщения для игрока.</param>
        void ShowError(string message);
        /// <summary>
        /// Уведомляет представление о победе игрока.
        /// </summary>
        void OnWinGame();
        /// <summary>
        /// Уведомляет представление о поражении игрока.
        /// </summary>
        void OnGameOver();
        /// <summary>
        /// Отображает на индикаторе, какая часть текущего игрового тика прошла.
        /// </summary>
        /// <param name="progress">Доля прошедшего интервала игрового тика в диапазоне от 0 до 1.</param>
        void ShowTickProgress(double progress);
    }
}
