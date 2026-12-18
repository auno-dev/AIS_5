using ConsoleApp;
using DataAccessLayer;
using Model;
using Model.Interfaces;
using Ninject;
using System;
using System.Windows.Forms;
using WindowsFormsApp;

using System.Windows;
using WpfApp;

namespace Presenter
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.WriteLine("1. Windows Forms");
            Console.WriteLine("2. Консоль");
            Console.WriteLine("3. WPF");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();

            if (choice == null || choice == "0")
                return;

            if (choice != "1" && choice != "2" && choice != "3")
            {
                Console.WriteLine("Неизвестный пункт меню.");
                return;
            }

            DatabaseInitializer.Initialize();

            using (IKernel kernel = new StandardKernel(new SimpleConfigModule(), new DataAccessModule()))
            {
                ILogic logic = kernel.Get<ILogic>();

                if (choice == "1")
                {
                    RunWinForms(logic);
                }
                else if (choice == "3")
                {
                    var app = new System.Windows.Application();
                    app.ShutdownMode = ShutdownMode.OnLastWindowClose;
                    ViewManager viewManager = new ViewManager(logic);
                    viewManager.Start();
                    app.Run();
                }
                else
                {
                    var consoleView = new ConsoleView();
                    using (var consolePresenter = new ConsolePresenter(consoleView, logic))
                    {
                        consoleView.Run();
                    }
                }
            }
        }
        private static void RunWinForms(ILogic logic) 
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            using (var mainform = new MainForm())
            {
                mainform.OpenShopRequest += () =>
                {
                    using (var shopForm = new ShopForm())
                    {
                        using (var presenter = new ShopPresenter(shopForm, logic))
                        {
                            shopForm.ShowDialog(mainform);
                        }
                    }
                };

                using (var mainPresenter = new MainPresenter(mainform, logic))
                {
                    System.Windows.Forms.Application.Run(mainform);
                }
            }
        }
    }
}
