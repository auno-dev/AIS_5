using System;

namespace Interfaces
{
    public interface IRecord
    {
        /// <summary>
        /// Уникальный идентификатор записи.
        /// </summary>
        Guid Id { get; }
    }
}
