using Model.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;

namespace WpfApp
{
    public sealed class ViewManager
    {
        private readonly ViewModelManager manager;

        private static class ViewFactoryStorage<TViewModel> where TViewModel : ViewModel.ViewModel
        {
            /// <summary>
            /// Фабрика создания представления, соответствующего указанному типу ViewModel.
            /// </summary>
            public static Func<View> CreateView { get; set; }
            /// <summary>
            /// Текущее открытое представление, соответствующее указанному типу ViewModel.
            /// </summary>
            public static View CurrentView { get; set; }
        }

        /// <summary>
        /// Создаёт менеджер представлений, регистрирует соответствия между ViewModel и окнами, подписывается на события менеджера ViewModel и показывает правила игры.
        /// </summary>
        public ViewManager(ILogic logic)
        {
            manager = new ViewModelManager(logic);
            Register<MainViewModel, MainWindow>();
            Register<ShopViewModel, ShopWindow>();
            Register<EditViewModel, EditWindow>();
            manager.ViewModelReady += OnViewModelReady;
            manager.ViewModelCloseRequested += OnCloseRequested;
            manager.ConfirmationRequested += Confirm;
            manager.GameFinished += FinishGame;
            MessageBox.Show("Your task is to assemble the strongest army of creatures in your world! Collect all 250 units to win.", "Start", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Регистрирует фабрику создания представления для указанного типа ViewModel.
        /// </summary>
        public void Register<TViewModel, TView>()
            where TViewModel : ViewModel.ViewModel where TView : View, new()
        {
            ViewFactoryStorage<TViewModel>.CreateView = () => new TView();
        }

        /// <summary>
        /// Запускает работу менеджера ViewModel для создания и отображения главного окна.
        /// </summary>
        public void Start() => manager.Start();

        /// <summary>
        /// Закрывает предыдущее представление данного типа, создаёт и открывает новое окно, устанавливает его ViewModel и настраивает освобождение ресурсов при закрытии.
        /// </summary>
        public void ShowView<TViewModel>(TViewModel viewModel, View owner = null)
            where TViewModel : ViewModel.ViewModel
        {
            var create = ViewFactoryStorage<TViewModel>.CreateView;
            if (create == null) throw new InvalidOperationException("View not registered.");

            CloseView<TViewModel>();
            var view = create();
            ViewFactoryStorage<TViewModel>.CurrentView = view;
            view.SetViewModel(viewModel);
            view.Closed += (sender, e) =>
            {
                if (ViewFactoryStorage<TViewModel>.CurrentView == view)
                    ViewFactoryStorage<TViewModel>.CurrentView = null;
                viewModel.Dispose();
            };

            if (owner == null)
            {
                Application.Current.MainWindow = view;
                view.Show();
            }
            else
            {
                view.Owner = owner;
                view.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                view.Show();
            }
        }

        /// <summary>
        /// Закрывает текущее представление указанного типа ViewModel, если оно открыто.
        /// </summary>
        public void CloseView<TViewModel>() where TViewModel : ViewModel.ViewModel
        {
            ViewFactoryStorage<TViewModel>.CurrentView?.Close();
        }

        private void OnViewModelReady(ViewModel.ViewModel viewModel)
        {
            if (viewModel is MainViewModel main) ShowView(main);
            else if (viewModel is ShopViewModel shop) ShowView(shop, ViewFactoryStorage<MainViewModel>.CurrentView);
            else if (viewModel is EditViewModel edit) ShowView(edit, ViewFactoryStorage<ShopViewModel>.CurrentView);
            else throw new InvalidOperationException("Unidentified ViewModel.");
        }

        private void OnCloseRequested(ViewModel.ViewModel viewModel)
        {
            if (viewModel is MainViewModel) CloseView<MainViewModel>();
            else if (viewModel is ShopViewModel) CloseView<ShopViewModel>();
            else if (viewModel is EditViewModel) CloseView<EditViewModel>();
        }

        private View ActiveView() => ViewFactoryStorage<EditViewModel>.CurrentView
            ?? ViewFactoryStorage<ShopViewModel>.CurrentView
            ?? ViewFactoryStorage<MainViewModel>.CurrentView;

        private bool Confirm(string message) =>
            MessageBox.Show(ActiveView(), message, "Confirmation", MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;

        private void FinishGame(string message)
        {
            var view = ActiveView();
            if (view == null) return;
            MessageBox.Show(view, message, "Game Over", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseView<EditViewModel>();
            CloseView<ShopViewModel>();
            CloseView<MainViewModel>();
        }
    }
}
