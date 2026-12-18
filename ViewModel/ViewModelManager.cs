using Model.Interfaces;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public sealed class ViewModelManager
    {
        private readonly ILogic logic;
        /// <summary>
        /// Возникает после инициализации ViewModel и передаёт её менеджеру представлений для открытия соответствующего окна.
        /// </summary>
        public event Action<ViewModel> ViewModelReady;
        /// <summary>
        /// Передаёт менеджеру представлений запрос на закрытие окна, связанного с указанной ViewModel.
        /// </summary>
        public event Action<ViewModel> ViewModelCloseRequested;
        /// <summary>
        /// Передаёт менеджеру представлений запрос на подтверждение действия и возвращает ответ пользователя.
        /// </summary>
        public event Func<string, bool> ConfirmationRequested;
        /// <summary>
        /// Уведомляет менеджер представлений о завершении игры и передаёт соответствующее сообщение.
        /// </summary>
        public event Action<string> GameFinished;

        /// <summary>
        /// Создаёт менеджер ViewModel, сохраняя общий экземпляр игровой логики для создаваемых ViewModel.
        /// </summary>
        public ViewModelManager(ILogic logic) 
        {
            this.logic = logic; 
        }

        /// <summary>
        /// Создаёт и инициализирует ViewModel главного окна, настраивая обработчики запросов магазина, подтверждения и завершения игры.
        /// </summary>
        public void Start()
        {
            var viewModel = new MainViewModel(logic);
            viewModel.ShopRequested += OpenShop;
            viewModel.ConfirmRequested += Confirm;
            viewModel.GameFinished += message => GameFinished?.Invoke(message);
            Initialize(viewModel);
        }
        private bool Confirm(string message) => ConfirmationRequested?.Invoke(message) == true;
        private void OpenShop()
        {
            var viewModel = new ShopViewModel(logic);
            viewModel.EditRequested += OpenEdit;
            viewModel.ConfirmRequested += Confirm;
            Initialize(viewModel);
        }
        private void OpenEdit(ShopUnitDto unit)
        {
            if (unit != null) 
            {
                Initialize(new EditViewModel(logic, unit));
            }
        }
        private void Initialize(ViewModel viewModel)
        {
            viewModel.CloseRequested += () => ViewModelCloseRequested?.Invoke(viewModel);
            try 
            { 
                viewModel.Initialize(ready => ViewModelReady?.Invoke(ready)); 
            }
            catch 
            { 
                viewModel.Dispose(); throw; 
            }
        }
    }
}
