using Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: каталог, армия игрока, покупка, продажа и редактирование.
    /// </summary>
    public interface IUnitService : IUnitServiceTrade, IUnitServiceRequest, IUnitServiceControl
    {
        /// <summary>
        /// Текущая стоимость генерации случайного юнита.
        /// </summary>
        int RandomUnitCost { get; }        
    }
}

