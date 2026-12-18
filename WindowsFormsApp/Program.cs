using Ninject;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        //[STAThread]
        //static void Main()
        //{
        //    Application.EnableVisualStyles();
        //    Application.SetCompatibleTextRenderingDefault(false);

        //    DatabaseInitializer.Initialize();

        //    var creator = new DapperUnitOfWorkCreate<Entity, GameState>(@"Data Source=(LocalDB)\MSSQLLocalDB;
        //                             AttachDbFilename=D:\Files\Just Files\Работы по вузу\Архитектура\AIS_1\Database\Database1.mdf;Integrated Security=True");

        //    using (IKernel kernel = new StandardKernel(new SimpleConfigModule(), new DataAccessModule()))
        //    using (ILogic logic = kernel.Get<ILogic>())
        //    {
        //        Application.Run(new MainForm(logic));
        //    }
        //}
    }
}
