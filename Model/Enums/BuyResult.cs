using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Enums
{
    public enum BuyResult
    {
        /// <summary>
        /// Юнит куплен и добавлен в армию игрока.
        /// </summary>
        Success,
        /// <summary>
        /// Для выполнения операции недостаточно золота.
        /// </summary>
        NotEnoughGold,
        /// <summary>
        /// Юнит с таким именем уже входит в армию игрока.
        /// </summary>
        AlreadyOwned,
        /// <summary>
        /// Юнит с переданным идентификатором отсутствует в каталоге.
        /// </summary>
        NotFound
    }
}
