using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;

namespace Model.Interfaces
{
    /// <summary>
    /// Управление игровой сессией: золото, исход игры, уведомления об изменениях.
    /// </summary>
    public interface IGameManager
    {
        /// <summary>
        /// Передаёт текущий запас золота, доход за тик и стоимость добавления случайного юнита для заголовка консоли.
        /// </summary>
        event Action<ConsoleHeaderDto> ConsoleHeaderInfo;
        /// <summary>
        /// Передаёт текущий запас золота и стоимость добавления случайного юнита для отображения в магазине.
        /// </summary>
        event Action<ShopBalanceDto> ShopBalanceInfo;
        /// <summary>
        /// Текущее количество золота игрока.
        /// </summary>
        long Gold { get; }

        /// <summary>
        /// Событие поражения в игре.
        /// </summary>
        event Action LoseGame;

        /// <summary>
        /// Событие победы в игре.
        /// </summary>
        event Action WinGame;

        /// <summary>
        /// Подписывает обработчики на событие изменения общего состояния.
        /// </summary>
        event Action StateChanged;

        /// <summary>
        /// Событие на изменение Армии
        /// </summary>
        event Action<IReadOnlyList<ArmyUnitDto>> UpdateArmyE;

        /// <summary>
        /// Подписывает обработчики на событие изменения количества золота.
        /// </summary>
        event Action<long> GoldChanged;

        /// <summary>
        /// Старт новой игры: сброс состояния, создание нового юнита и сохранение.
        /// </summary>
        void NewGame();
        /// <summary>
        /// Формирует данные для заголовка консоли и передаёт их через событие <see cref="ConsoleHeaderInfo"/>.
        /// </summary>
        void RequestConsoleHeader();
        /// <summary>
        /// Формирует данные о балансе магазина и передаёт их через событие <see cref="ShopBalanceInfo"/>.
        /// </summary>
        void RequestShopBalance();
    }
}

