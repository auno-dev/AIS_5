using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Фасад игровой логики: объединяет прогрессию, тики, юнитов и управление игрой.
    /// </summary>
    public interface ILogic : IProgressionService, ITick, IUnitService, IGameManager, IDisposable
    {
    }
}
