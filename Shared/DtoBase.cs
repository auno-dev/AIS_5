using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    public abstract class DtoBase : INotifyPropertyChanged
    {
        /// <summary>
        /// Возникает при изменении свойства DTO и уведомляет подписчиков о необходимости обновления данных.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}