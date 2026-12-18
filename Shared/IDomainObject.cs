using System;

namespace Shared
{
    /// <summary>
    /// Объект доменной модели с уникальным идентификатором.
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// Индивидуальный идентификатор объекта доменной модели.
        /// </summary>
        Guid Id { get; }
    }
}
