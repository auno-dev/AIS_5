using Shared;
using Shared.DTO;
using System.Collections.Generic;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: запросы к каталогу и армии игрока, группировка и фильтрация.
    /// </summary>
    public interface IUnitServiceRequest
    {
        /// <summary>
        /// Возвращает каталог доступных юнитов.
        /// </summary>
        /// <returns>Список записей магазина с характеристиками юнитов и признаком наличия каждого в армии.</returns>
        IReadOnlyList<ShopUnitDto> GetUnitCatalog();

        /// <summary>
        /// Возвращает список купленных юнитов игрока.
        /// </summary>
        /// <returns>Список купленных юнитов с данными для отображения армии.</returns>
        IReadOnlyList<ArmyUnitDto> GetPlayerUnits();

        /// <summary>
        /// Возвращает юнитов каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        /// <returns>Юниты каталога, цена которых не превышает доступное золото.</returns>
        List<Entity> GetAffordableUnits();

        /// <summary>
        /// Возвращает юнитов каталога указанной расы.
        /// </summary>
        /// <param name="race">Раса юнита.</param>
        /// <returns>Список юнитов каталога указанной расы.</returns>
        List<Entity> GetUnitsByRace(Race race);

        /// <summary>
        /// Группирует армию игрока по расам.
        /// </summary>
        /// <returns>Словарь, в котором названию расы соответствует список юнитов этой расы из армии.</returns>
        Dictionary<string, List<Entity>> GetPlayerUnitsByRace();

        /// <summary>
        /// Группирует армию игрока по рангам.
        /// </summary>
        /// <returns>Словарь, в котором названию ранга соответствует список юнитов этого ранга из армии.</returns>
        Dictionary<string, List<Entity>> GetPlayerUnitsByRank();

        /// <summary>
        /// Группирует каталог юнитов по расам.
        /// </summary>
        /// <returns>Словарь, в котором названию расы соответствует список юнитов этой расы из магазина.</returns>
        Dictionary<string, List<Entity>> GetCatalogUnitsByRace();

        /// <summary>
        /// Группирует каталог юнитов по рангам.
        /// </summary>
        /// <returns>Словарь, в котором названию ранга соответствует список юнитов этого ранга из магазина.</returns>
        Dictionary<string, List<Entity>> GetCatalogUnitsByRank();

        /// <summary>
        /// Общая доходность юнитов игрока (без множителя престижа).
        /// </summary>
        /// <returns>Сумма доходов юнитов армии с учётом их уровней и рангов, до применения престижа.</returns>
        int GetTotalYield();

        /// <summary>
        /// Проверяет наличие юнита в армии игрока по имени.
        /// </summary>
        /// <param name="unit">Юнит, имя которого нужно проверить в армии игрока.</param>
        /// <returns>true, если в армии есть юнит с таким именем, иначе false.</returns>
        bool IsUnitOwnedbyName(Entity unit);
    }
}
