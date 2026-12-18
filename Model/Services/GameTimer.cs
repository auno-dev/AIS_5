using System;
using System.Timers;

namespace Model.Services
{
    public class GameTimer : IDisposable
    {
        private readonly Timer _timer;
        private DateTime _lastTickTime;
        private readonly object _lock = new object();
        /// <summary>
        /// Текущий интервал срабатывания таймера.
        /// </summary>
        public TimeSpan Interval { get; private set; }
        /// <summary>
        /// Указывает, запущен ли таймер в данный момент.
        /// </summary>
        public bool IsRunning => _timer.Enabled;
        /// <summary>
        /// Событие, возникающее при каждом тике таймера.
        /// </summary>
        public event Action OnTick;
        /// <summary>
        /// Событие, возникающее при изменении интервала таймера.
        /// </summary>
        public event Action<TimeSpan> OnIntervalChanged;
        /// <summary>
        /// Событие, возникающее при запуске таймера.
        /// </summary>
        public event Action OnStarted;
        /// <summary>
        /// Событие, возникающее при остановке таймера.
        /// </summary>
        public event Action OnStopped;
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="GameTimer"/> с заданным интервалом.
        /// </summary>
        /// <param name="initialInterval">Начальный интервал таймера (должен быть больше нуля).</param>
        /// <exception cref="ArgumentException">Вызывается, если интервал меньше или равен нулю.</exception>
        public GameTimer(TimeSpan initialInterval)
        {
            if (initialInterval <= TimeSpan.Zero)
                throw new ArgumentException("Интервал должен быть больше нуля", nameof(initialInterval));

            Interval = initialInterval;
            _timer = new Timer(Interval.TotalMilliseconds)
            {
                AutoReset = true
            };
            _timer.Elapsed += HandleElapsed;
        }
        /// <summary>
        /// Запускает таймер. Если таймер уже запущен, метод не выполняет никаких действий.
        /// </summary>
        public void Start()
        {
            lock (_lock)
            {
                if (IsRunning) return;
                _lastTickTime = DateTime.UtcNow;
                _timer.Start();
                OnStarted?.Invoke();
            }
        }
        /// <summary>
        /// Останавливает таймер. Если таймер уже остановлен, метод не выполняет никаких действий.
        /// </summary>
        public void Stop()
        {
            lock (_lock)
            {
                if (!IsRunning) return;
                _timer.Stop();
                OnStopped?.Invoke();
            }
        }
        /// <summary>
        /// Устанавливает новый интервал таймера. Если новый интервал меньше или равен нулю, метод не выполняет никаких действий.
        /// </summary>
        /// <param name="newInterval">Новая положительная длительность интервала между тиками.</param>
        public void SetInterval(TimeSpan newInterval)
        {
            if (newInterval <= TimeSpan.Zero) return;

            lock (_lock)
            {
                Interval = newInterval;
                _timer.Interval = Interval.TotalMilliseconds;
                OnIntervalChanged?.Invoke(Interval);
            }
        }
        /// <summary>
        /// Изменяет текущий интервал на заданное смещение. Если результат будет меньше или равен нулю, метод не выполняет никаких действий.
        /// </summary>
        /// <param name="delta">Смещение, которое прибавляется к текущей длительности интервала.</param>
        public void ModifyInterval(TimeSpan delta)
        {
            SetInterval(Interval + delta);
        }
        /// <summary>
        /// Умножает текущий интервал на заданный коэффициент. Если коэффициент меньше или равен нулю, метод не выполняет никаких действий.
        /// </summary>
        /// <param name="factor">Положительный коэффициент, на который умножается длительность интервала.</param>
        public void MultiplyInterval(double factor)
        {
            if (factor <= 0) return;
            SetInterval(TimeSpan.FromMilliseconds(Interval.TotalMilliseconds * factor));
        }

        /// <summary>
        /// Вызывает тик вне очереди
        /// </summary>
        public void ForceTick()
        {
            _lastTickTime = DateTime.UtcNow;
            OnTick?.Invoke();
        }

        /// <summary>
        /// Возвращает прогресс текущего интервала от 0.0 до 1.0
        /// </summary>
        /// <returns>Доля прошедшего интервала от 0 до 1. При остановленном таймере возвращает 0.</returns>
        public double GetProgressFraction()
        {
            if (!IsRunning) return 0.0;
            var elapsed = DateTime.UtcNow - _lastTickTime;
            double progress = elapsed.TotalMilliseconds / Interval.TotalMilliseconds;
            return Math.Max(0.0, Math.Min(progress, 1.0));
            //Math.Clamp(progress, 0.0, 1.0);
        }
        /// <summary>
        /// Обработчик события Elapsed таймера, вызывающий событие OnTick
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleElapsed(object sender, ElapsedEventArgs e)
        {
            _lastTickTime = DateTime.UtcNow;
            OnTick?.Invoke();
        }
        /// <summary>
        /// Освобождает ресурсы таймера
        /// </summary>
        public void Dispose()
        {
            _timer.Elapsed -= HandleElapsed;
            _timer.Dispose();
        }
    }
}
