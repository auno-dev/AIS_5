
using System.Windows;

namespace WpfApp
{
    public partial class View : Window
    {
        /// <summary>
        /// Устанавливает ViewModel в качестве источника данных представления
        /// </summary>
        /// <param name="viewModel">ViewModel, привязываемая к представлению</param>
        public void SetViewModel(ViewModel.ViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}
