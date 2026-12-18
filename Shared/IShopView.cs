using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Определяет взаимодействие с магазином для отображения баланса и каталога, покупки юнитов и изменения каталога.
    /// </summary>
    public interface IShopView
    {
        /// <summary>
        /// Передаёт идентификатор юнита каталога, которого игрок хочет купить.
        /// </summary>
        event Action<Guid> BuyRequest;
        /// <summary>
        /// Передаёт название расы, выбранной для генерации нового юнита каталога.
        /// </summary>
        event Action<string> AddRandomRequest;
        /// <summary>
        /// Передаёт идентификатор юнита для удаления из каталога.
        /// </summary>
        event Action<Guid> RemoveRequest;
        /// <summary>
        /// Передаёт запрос на изменение базового дохода и цены выбранного юнита каталога.
        /// </summary>
        event Action<EditUnitDto> EditRequest;
        /// <summary>
        /// Сообщает игроку об успешной покупке или добавлении случайного юнита.
        /// </summary>
        void PurchaseSuccess();
        /// <summary>
        /// Показывает игроку сообщение об ошибке операции в магазине.
        /// </summary>
        /// <param name="msg">Текст ошибки операции в магазине.</param>
        void PurchaseError(string msg);
        /// <summary>
        /// Отображает остаток золота и текущую стоимость добавления случайного юнита.
        /// </summary>
        /// <param name="balanceDto">Текущий запас золота и стоимость генерации юнита для магазина.</param>
        void ShowBalance(ShopBalanceDto balanceDto);
        /// <summary>
        /// Обновляет каталог магазина и отображает его с учётом выбранных настроек списка.
        /// </summary>
        /// <param name="units">Записи каталога с характеристиками юнитов и признаком их наличия в армии.</param>
        void ShowCatalog(IReadOnlyList<ShopUnitDto> units);
        /// <summary>
        /// Заполняет список рас для добавления случайного юнита.
        /// </summary>
        /// <param name="raceNames">Названия рас, доступные для выбора.</param>
        void SetAvailableRaces(string[] raceNames);
    }
}
