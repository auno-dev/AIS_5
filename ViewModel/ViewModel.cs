using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace ViewModel
{
    public abstract class ViewModel : INotifyPropertyChanged, IDisposable
    {
        private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        private bool disposed;
        private string status;
        /// <summary>
        /// Возникает при изменении свойства ViewModel и уведомляет подписчиков о необходимости обновления привязок.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Возникает при запросе ViewModel на закрытие связанного с ней представления.
        /// </summary>
        public event Action CloseRequested;

        /// <summary>
        /// Текущее информационное сообщение или сообщение об ошибке, отображаемое в представлении.
        /// </summary>
        public string Status
        {
            get => status;
            protected set => SetProperty(ref status, value);
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return;
            field = value;
            OnPropertyChanged(name);
        }

        protected void OnUi(Action action)
        {
            if (dispatcher.HasShutdownStarted) return;
            dispatcher.BeginInvoke(new Action(() => { if (!disposed) action(); }));
        }

        protected void Run(Action action)
        {
            try 
            { 
                action(); 
            }
            catch (Exception ex) 
            { 
                Status = ex.Message; 
            }
        }

        protected void Close() => CloseRequested?.Invoke();
        /// <summary>
        /// Определяет порядок инициализации ViewModel и уведомления о её готовности через метод обратного вызова.
        /// </summary>
        public abstract void Initialize(Action<ViewModel> callback);
        /// <summary>
        /// Помечает ViewModel как освобождённую, чтобы предотвратить выполнение отложенных обновлений интерфейса.
        /// </summary>
        public virtual void Dispose() { disposed = true; }
    }
}
