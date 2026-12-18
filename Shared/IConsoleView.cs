using Shared.DTO;
using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Определяет команды игрока и способы отображения игровых данных в консоли.
    /// </summary>
    public interface IConsoleView
    {
        /// <summary>
        /// Возникает при выборе юнита для покупки. Передаёт выбранную запись каталога.
        /// </summary>
        event Action<ShopUnitDto> BuyRequest;
        /// <summary>
        /// Возникает при выборе команды добавления случайного юнита в каталог.
        /// </summary>
        event Action AddRandomRequest;
        /// <summary>
        /// Передаёт запрос на изменение базового дохода и цены выбранного юнита каталога.
        /// </summary>
        event Action<EditUnitDto> EditRequest;
        /// <summary>
        /// Возникает при выборе юнита для удаления из каталога. Передаёт выбранную запись каталога.
        /// </summary>
        event Action<ShopUnitDto> RemoveRequest;
        /// <summary>
        /// Возникает, когда консоли нужен актуальный список юнитов магазина.
        /// </summary>
        event Action CatalogRequest;
        /// <summary>
        /// Возникает, когда консоли нужен актуальный состав армии игрока.
        /// </summary>
        event Action ArmyRequest;
        /// <summary>
        /// Возникает при выборе юнита для продажи. Передаёт выбранную запись армии.
        /// </summary>
        event Action<ArmyUnitDto> SellRequest;
        /// <summary>
        /// Возникает при запросе текущего уровня престижа и условий его повышения.
        /// </summary>
        event Action PrestigeInfoRequest;
        /// <summary>
        /// Возникает, когда игрок запрашивает повышение престижа.
        /// </summary>
        event Action PrestigeRequest;
        /// <summary>
        /// Передаёт новые значения баланса, дохода и стоимости генерации для следующего обновления заголовка.
        /// </summary>
        /// <param name="header">Баланс, доход за тик и стоимость добавления случайного юнита.</param>
        void SetHeader(ConsoleHeaderDto header);
        /// <summary>
        /// Выводит сообщение игроку в консоли.
        /// </summary>
        /// <param name="message">Текст сообщения для игрока.</param>
        void ShowMessage(string message);
        /// <summary>
        /// Показывает доступные расы и считывает название, введённое игроком.
        /// </summary>
        /// <param name="raceNames">Названия рас, доступные для выбора.</param>
        /// <returns>Строка, введённая игроком для выбора расы.</returns>
        string ReadRace(string[] raceNames);
        /// <summary>
        /// Задаёт список юнитов, который консоль использует при показе магазина.
        /// </summary>
        /// <param name="units">Записи каталога с характеристиками юнитов и признаком их наличия в армии.</param>
        void SetCatalog(IReadOnlyList<ShopUnitDto> units);
        /// <summary>
        /// Задаёт список купленных юнитов для вывода армии в консоли.
        /// </summary>
        /// <param name="units">Записи юнитов армии с доходом и ценой продажи.</param>
        void SetArmy(IReadOnlyList<ArmyUnitDto> units);
        /// <summary>
        /// Задаёт сведения об уровне престижа и условиях его повышения для меню престижа.
        /// </summary>
        /// <param name="info">Уровень и множитель престижа, требуемый доход и доступность повышения.</param>
        void SetPrestigeInfo(PrestigeDto info);
        /// <summary>
        /// Уведомляет представление о победе игрока.
        /// </summary>
        void OnWinGame();
        /// <summary>
        /// Уведомляет представление о поражении игрока.
        /// </summary>
        void OnGameOver();
    }
}
