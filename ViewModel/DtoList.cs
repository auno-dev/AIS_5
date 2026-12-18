using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Shared;

namespace ViewModel
{
    internal static class DtoList
    {
        /// <summary>
        /// Синхронизирует список DTO по уникальным идентификаторам, обновляя существующие экземпляры и добавляя новые записи.
        /// </summary>
        public static List<T> Synchronize<T>(IEnumerable<T> current, IEnumerable<T> incoming,
            Func<T, Guid> getId, Action<T, T> update) where T : DtoBase
        {
            var existing = current.ToDictionary(getId);
            var result = new List<T>();

            foreach (T row in incoming)
            {
                if (existing.TryGetValue(getId(row), out T dto))
                {
                    update(dto, row);
                    result.Add(dto);
                }
                else
                {
                    result.Add(row);
                }
            }

            return result;
        }
        /// <summary>
        /// Заменяет элементы списка привязки при изменении его состава или порядка и уведомляет представление об обновлении.
        /// </summary>
        public static void ReplaceRows<T>(BindingList<T> target, List<T> rows) where T : DtoBase
        {
            if (target.SequenceEqual(rows)) return;

            target.RaiseListChangedEvents = false;
            try
            {
                target.Clear();
                foreach (T row in rows) target.Add(row);
            }
            finally
            {
                target.RaiseListChangedEvents = true;
                target.ResetBindings();
            }
        }
    }
}
