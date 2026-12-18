using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Enums
{
    public enum AddRandomResult
    {
        /// <summary>
        /// Случайный юнит добавлен в каталог, стоимость генерации списана.
        /// </summary>
        Success,
        /// <summary>
        /// Для выполнения операции недостаточно золота.
        /// </summary>
        NotEnoughGold,
        /// <summary>
        /// Для выбранной расы исчерпаны доступные имена юнитов каталога.
        /// </summary>
        NoMoreUnits,
    }
}
