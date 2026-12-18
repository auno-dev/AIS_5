using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace ConsoleApp
{
    public class ConsoleView : IConsoleView
    {
        private readonly object headerLock = new object();
        private IReadOnlyList<ShopUnitDto> catalog = Array.Empty<ShopUnitDto>();
        private IReadOnlyList<ArmyUnitDto> army = Array.Empty<ArmyUnitDto>();
        private PrestigeDto prestigeInfo;
        private ConsoleHeaderDto newHeader;
        private ConsoleHeaderDto currentHeader;
        bool gameOver = false;
        bool gameWon = false;
        string currentTitle = "";

        int SafeWidth
        {
            get
            {
                try { return Math.Max(40, Console.WindowWidth - 1); }
                catch { return 79; }
            }
        }

        /// <summary>
        /// Возникает при выборе юнита для покупки. Передаёт выбранную запись каталога.
        /// </summary>
        public event Action<ShopUnitDto> BuyRequest;
        /// <summary>
        /// Возникает при выборе команды добавления случайного юнита в каталог.
        /// </summary>
        public event Action AddRandomRequest;
        /// <summary>
        /// Передаёт запрос на изменение базового дохода и цены выбранного юнита каталога.
        /// </summary>
        public event Action<EditUnitDto> EditRequest;
        /// <summary>
        /// Возникает при выборе юнита для удаления из каталога. Передаёт выбранную запись каталога.
        /// </summary>
        public event Action<ShopUnitDto> RemoveRequest;
        /// <summary>
        /// Возникает, когда консоли нужен актуальный список юнитов магазина.
        /// </summary>
        public event Action CatalogRequest;
        /// <summary>
        /// Возникает, когда консоли нужен актуальный состав армии игрока.
        /// </summary>
        public event Action ArmyRequest;
        /// <summary>
        /// Возникает при выборе юнита для продажи. Передаёт выбранную запись армии.
        /// </summary>
        public event Action<ArmyUnitDto> SellRequest;
        /// <summary>
        /// Возникает при запросе текущего уровня престижа и условий его повышения.
        /// </summary>
        public event Action PrestigeInfoRequest;
        /// <summary>
        /// Возникает, когда игрок запрашивает повышение престижа.
        /// </summary>
        public event Action PrestigeRequest;

        /// <summary>
        /// Выводит вступление и открывает главное меню консольной игры.
        /// </summary>
        public void Run()
        {   
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }
            Console.WriteLine("Перед вами стоит задача собрать самую сильную армию существ вашего мира! Соберите все 250 юнитов, чтобы победить" +
                "\n\n* Нажмите любую кнопку чтобы продолжить *");
            Console.ReadKey(true);
            Console.Clear();
            MainMenu();
        }

        /// <summary>
        /// Передаёт новые значения баланса, дохода и стоимости генерации для следующего обновления заголовка.
        /// </summary>
        /// <param name="header">Баланс, доход за тик и стоимость добавления случайного юнита.</param>
        public void SetHeader(ConsoleHeaderDto header)
        {
            lock (headerLock)
            {
                newHeader = header;
            }
        }
        /// <summary>
        /// Задаёт список юнитов, который консоль использует при показе магазина.
        /// </summary>
        /// <param name="units">Записи каталога с характеристиками юнитов и признаком их наличия в армии.</param>
        public void SetCatalog(IReadOnlyList<ShopUnitDto> units)
        {
            catalog = units;
        }

        /// <summary>
        /// Задаёт список купленных юнитов для вывода армии в консоли.
        /// </summary>
        /// <param name="units">Записи юнитов армии с доходом и ценой продажи.</param>
        public void SetArmy(IReadOnlyList<ArmyUnitDto> units)
        {
            army = units;
        }

        /// <summary>
        /// Задаёт сведения об уровне престижа и условиях его повышения для меню престижа.
        /// </summary>
        /// <param name="info">Уровень и множитель престижа, требуемый доход и доступность повышения.</param>
        public void SetPrestigeInfo(PrestigeDto info)
        {
            prestigeInfo = info;
        }
        /// <summary>
        /// Выводит сообщение игроку в консоли.
        /// </summary>
        /// <param name="message">Текст сообщения для игрока.</param>
        public void ShowMessage(string message)
        {
            Console.WriteLine();
            Console.WriteLine(message);
        }

        /// <summary>
        /// Показывает доступные расы и считывает название, введённое игроком.
        /// </summary>
        /// <param name="raceNames">Названия рас, доступные для выбора.</param>
        /// <returns>Строка, введённая игроком для выбора расы.</returns>
        public string ReadRace(string[] raceNames)
        {
            Console.Write($"Раса ({string.Join(", ", raceNames)}): ");
            return ReadLineLive();
        }

        /// <summary>
        /// Помечает игру как выигранную для показа экрана победы в цикле консольного ввода.
        /// </summary>
        public void OnWinGame()
        {
            gameWon = true;
        }
        /// <summary>
        /// Помечает игру как проигранную для показа экрана поражения в цикле консольного ввода.
        /// </summary>
        public void OnGameOver()
        {
            gameOver = true;
        }

        private bool TryApplyHeaderUpdate()
        {
            lock (headerLock)
            {
                if (newHeader == null) return false;

                currentHeader = newHeader;
                newHeader = null;
                return true;
            }
        }

        /// <summary>
        /// Заменяет Console.ReadLine: пока пользователь печатает,
        /// на каждый тик перерисовывает верхнюю строку с золотом.
        /// </summary>
        string ReadLineLive()
        {
            var sb = new StringBuilder();
            while (true)
            {
                if (gameOver) HandleGameOver();
                if (gameWon) HandleWinGame();
                if (TryApplyHeaderUpdate()) RefreshHeader();

                if (Console.KeyAvailable)
                {
                    var k = Console.ReadKey(true);
                    if (k.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return sb.ToString();
                    }
                    if (k.Key == ConsoleKey.Backspace)
                    {
                        if (sb.Length > 0)
                        {
                            sb.Length--;
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(k.KeyChar))
                    {
                        sb.Append(k.KeyChar);
                        Console.Write(k.KeyChar);
                    }
                }
                else
                {
                    Thread.Sleep(20);
                }
            }
        }

        /// <summary>
        /// Заменяет Console.ReadKey: ждёт любую клавишу,
        /// попутно обновляя шапку по тику.
        /// </summary>
        void ReadKeyLive()
        {
            while (!Console.KeyAvailable)
            {
                if (gameOver) HandleGameOver();
                if (gameWon) HandleWinGame();
                if (TryApplyHeaderUpdate()) RefreshHeader();
                Thread.Sleep(20);
            }
            Console.ReadKey(true);
        }

        /// <summary>
        /// Пауза
        /// </summary>
        void Pause()
        {
            Console.WriteLine("\nНажмите любую клавишу...");
            ReadKeyLive();
        }

        /// <summary>
        /// Отображает экран проигрыша
        /// </summary>
        void HandleGameOver()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("================================================");
            Console.WriteLine("                 ВЫ ПРОИГРАЛИ!");
            Console.WriteLine("================================================");
            Console.WriteLine("У вас закончилось золото, и нет дохода от армии. Как вы вообще умумдрились?!");
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
            Environment.Exit(0);
        }

        /// <summary>
        /// Отображает экран победы при достижении 250 юнитов и завершает работу программы.
        /// </summary>
        void HandleWinGame()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("================================================");
            Console.WriteLine("                 ВЫ ПОБЕДИЛИ!");
            Console.WriteLine("================================================");
            Console.WriteLine("Поздравляем! Вы собрали великую армию из 250 юнитов!");
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
            Environment.Exit(0);
        }

        string BuildHeader(string title)
        {
            return $"<==> {title} <==> Золото: {currentHeader.Gold} <==> Доход/тик: {currentHeader.GoldPerTick} <==> Цена генерации: {currentHeader.RandomUnitCost} <==>";
        }

        /// <summary>Печатает заголовок и подчёркивание, ставит курсор в начало следующей строки.</summary>
        void BeginScreen(string title)
        {
            TryApplyHeaderUpdate();
            currentTitle = title;
            Console.Clear();
            Console.WriteLine(BuildHeader(title));
            Console.WriteLine(new string('-', Math.Min(BuildHeader(title).Length, SafeWidth)));
        }
        /// <summary>Перерисовывает только строку 0 (заголовок с золотом), не трогая ввод.</summary>
        void RefreshHeader()
        {
            int x, y;
            try { x = Console.CursorLeft; y = Console.CursorTop; }
            catch { return; }

            try
            {
                Console.SetCursorPosition(0, 0);
                string line = BuildHeader(currentTitle);
                if (line.Length > SafeWidth) line = line.Substring(0, SafeWidth);
                Console.Write(line.PadRight(SafeWidth));
                Console.SetCursorPosition(x, y);
            }
            catch { }
        }

        void MainMenu()
        {
            while (true)
            {
                PrestigeInfoRequest?.Invoke();
                BeginScreen("ГЛАВНОЕ МЕНЮ");
                Console.WriteLine("1. Моя армия");
                Console.WriteLine("2. Магазин");
                string prestigeTag;
                if (prestigeInfo.IsMaxPrestige)
                {
                    prestigeTag = "(макс.)";
                }
                else if (prestigeInfo.CanPrestige)
                {
                    prestigeTag = "(доступен)";
                }
                else
                {
                    prestigeTag = "(нужно " + prestigeInfo.RequiredIncome + "/тик)";
                }

                Console.WriteLine("3. Престиж ×" + prestigeInfo.IncomeMultiplier + " " + prestigeTag);
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                switch (ReadLineLive())
                {
                    case "1": ArmyMenu(); break;
                    case "2": ShopMenu(); break;
                    case "3": PrestigeMenu(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("\nНеверный ввод.");
                        Pause();
                        break;
                }
            }
        }
        void ArmyMenu()
        {
            string sortBy = null;
            string groupBy = null;
            bool descending = false;

            while (true)
            {
                BeginScreen("МОЯ АРМИЯ");

                ArmyRequest?.Invoke();
                var display = BuildArmyDisplay(sortBy, descending, groupBy);

                if (display.Count == 0)
                {
                    Console.WriteLine("У вас пока нет юнитов. Купите кого-нибудь в магазине!");
                    Pause();
                    return;
                }

                PrintArmyUnits(display, groupBy);

                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine($"Сортировка:  {(sortBy ?? "нет")} ({(descending ? "убыв." : "возр.")})");
                Console.WriteLine($"Группировка: {(groupBy ?? "нет")}");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("1. Продать юнита");
                Console.WriteLine("2. Изменить сортировку");
                Console.WriteLine("3. Изменить группировку");
                Console.WriteLine("4. Переключить направление сортировки");
                Console.WriteLine("0. Назад");
                Console.Write("\nВаш выбор: ");

                switch (ReadLineLive())
                {
                    case "0": return;
                    case "1": SellUnit(display); break;
                    case "2": sortBy = ChooseSort(); break;
                    case "3": groupBy = ChooseGroup(); break;
                    case "4": descending = !descending; break;
                }
            }
        }
        void SellUnit(List<ArmyUnitDto> display)
        {
            Console.Write("\nНомер юнита для продажи: ");

            if (!int.TryParse(ReadLineLive(), out int number) || number < 1 || number > display.Count)
            {
                ShowMessage("Неверный номер.");
                Pause();
                return;
            }

            SellRequest?.Invoke(display[number - 1]);
            Pause();
        }

        void ShopMenu()
        {
            string sortBy = null;
            string groupBy = null;
            bool descending = false;

            while (true)
            {
                BeginScreen("МАГАЗИН ЮНИТОВ");

                CatalogRequest?.Invoke();
                var display = BuildCatalogDisplay(sortBy, descending, groupBy);

                if (display.Count == 0)
                    Console.WriteLine("Каталог пуст.");
                else
                    PrintCatalogUnits(display, groupBy);

                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine($"Сортировка:  {(sortBy ?? "нет")} ({(descending ? "убыв." : "возр.")})");
                Console.WriteLine($"Группировка: {(groupBy ?? "нет")}");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("1. Купить юнита");
                Console.WriteLine($"2. Добавить случайного юнита (цена: {currentHeader.RandomUnitCost})");
                Console.WriteLine("3. Редактировать юнита");
                Console.WriteLine("4. Удалить юнита из каталога");
                Console.WriteLine("5. Изменить сортировку");
                Console.WriteLine("6. Изменить группировку");
                Console.WriteLine("7. Переключить направление сортировки");
                Console.WriteLine("0. Назад");
                Console.Write("\nВаш выбор: ");

                switch (ReadLineLive())
                {
                    case "0": return;
                    case "1": BuyUnit(display); break;
                    case "2": AddRandomUnit(); break;
                    case "3": EditCatalogUnit(display); break;
                    case "4": RemoveCatalogUnit(display); break;
                    case "5": sortBy = ChooseSort(); break;
                    case "6": groupBy = ChooseGroup(); break;
                    case "7": descending = !descending; break;
                }
            }
        }
        void PrestigeMenu()
        {
            BeginScreen("ПРЕСТИЖ");
            PrestigeInfoRequest?.Invoke();

            Console.WriteLine($"Текущий уровень:  {prestigeInfo.Level}");
            Console.WriteLine($"Множитель дохода: ×{prestigeInfo.IncomeMultiplier}");
            Console.WriteLine($"Доход сейчас:     {currentHeader.GoldPerTick}/тик");

            if (prestigeInfo.IsMaxPrestige)
            {
                ShowMessage("Достигнут максимальный уровень престижа.");
                Pause();
                return;
            }

            Console.WriteLine($"Требуется доход:  {prestigeInfo.RequiredIncome}/тик");

            if (!prestigeInfo.CanPrestige)
            {
                ShowMessage("Недостаточный доход для престижа.");
                Pause();
                return;
            }

            Console.Write("\nВыполнить престиж? (y/n): ");
            string answer = ReadLineLive().Trim();

            if (string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
                PrestigeRequest?.Invoke();
            else
                ShowMessage("Отменено.");

            Pause();
        }
        void BuyUnit(List<ShopUnitDto> display)
        {
            Console.Write("\nНомер юнита для покупки: ");

            if (!int.TryParse(ReadLineLive(), out int number)
                || number < 1
                || number > display.Count)
            {
                ShowMessage("Неверный номер.");
                Pause();
                return;
            }

            var selectedUnit = display[number - 1];
            BuyRequest?.Invoke(selectedUnit);

            Pause();
        }

        void AddRandomUnit()
        {
            BeginScreen("СЛУЧАЙНЫЙ ЮНИТ");

            Console.WriteLine($"Стоимость генерации: {currentHeader.RandomUnitCost} золота");
            Console.WriteLine($"Ваше золото: {currentHeader.Gold}");
            Console.WriteLine();

            AddRandomRequest?.Invoke();
            Pause();
        }

        void EditCatalogUnit(List<ShopUnitDto> display)
        {
            if (display.Count == 0) return;

            Console.Write("\nНомер юнита для редактирования: ");
            if (!int.TryParse(ReadLineLive(), out int idx) || idx <= 0 || idx > display.Count)
            {
                Console.WriteLine("\nНеверный номер.");
                Pause();
                return;
            }

            var unit = display[idx - 1];
            Console.WriteLine($"\nРедактирование: {unit.Name}");
            Console.WriteLine($"Текущий доход: {unit.BaseYield}, текущая цена: {unit.Price}");

            int newYield = ReadIntMin("Новый доход (>= 0): ", 0);
            int newPrice = ReadIntMin("Новая цена (>= 1): ", 1);

            var changes = new EditUnitDto(unit.Id, newYield, newPrice);
            EditRequest?.Invoke(changes);
            Pause();
        }

        void RemoveCatalogUnit(List<ShopUnitDto> display)
        {
            Console.Write("\nНомер юнита для удаления: ");
            if (int.TryParse(ReadLineLive(), out int idx) && idx > 0 && idx <= display.Count)
            {
                var unit = display[idx - 1];
                RemoveRequest?.Invoke(unit);
            }
            else
                Console.WriteLine("\nНеверный номер.");
            Pause();
        }
        /// <summary>Применяет сортировку к последовательности юнитов.</summary>
        List<ArmyUnitDto> SortUnits(IEnumerable<ArmyUnitDto> units, string sortBy, bool descending)
        {
            IEnumerable<ArmyUnitDto> sorted = units;
            switch (sortBy)
            {
                case "Name": sorted = units.OrderBy(e => e.Name); break;
                case "Level": sorted = units.OrderBy(e => e.Level); break;
                case "Yield": sorted = units.OrderBy(e => e.Yield); break;
                case "Price": sorted = units.OrderBy(e => e.Price); break;
            }
            if (descending) sorted = sorted.Reverse();
            return sorted.ToList();
        }

        /// <summary>
        /// Формирует плоский список армии игрока с учётом сортировки и группировки.
        /// Группировка выполняется методами Logic.GetPlayerUnitsByRace / ByRank.
        /// </summary>
        List<ArmyUnitDto> BuildArmyDisplay(string sortBy, bool descending, string groupBy)
        {
            if (groupBy == null) return SortUnits(army, sortBy, descending);

            var groups = army.GroupBy(unit => groupBy == "Race" ? unit.Race : unit.Rank);

            return groups.SelectMany(group => SortUnits(group, sortBy, descending)).ToList();
        }

        /// <summary>
        /// Формирует плоский список каталога с учётом сортировки и группировки.
        /// Группировка каталога делается вручную (методов в Logic нет).
        /// </summary>
        List<ShopUnitDto> BuildCatalogDisplay(string sortBy, bool descending, string groupBy)
        {

            if (groupBy == null) return SortRows(catalog);

            var groups = catalog.GroupBy(unit => groupBy == "Race" ? unit.Race : unit.Rank);

            return groups.SelectMany(group => SortRows(group)).ToList();

            List<ShopUnitDto> SortRows(IEnumerable<ShopUnitDto> rows)
            {
                switch (sortBy)
                {
                    case "Name": rows = rows.OrderBy(unit => unit.Name); break;
                    case "Level": rows = rows.OrderBy(unit => unit.Level); break;
                    case "Yield": rows = rows.OrderBy(unit => unit.Yield); break;
                    case "Price": rows = rows.OrderBy(unit => unit.Price); break;
                }

                if (descending) rows = rows.Reverse();

                return rows.ToList();
            }
        }

        void PrintArmyUnits(List<ArmyUnitDto> display, string groupBy)
        {
            string currentGroup = null;
            for (int i = 0; i < display.Count; i++)
            {
                var unit = display[i];

                if (groupBy != null)
                {
                    string g = groupBy == "Race" ? unit.Race.ToString() : unit.Rank.ToString();
                    if (g != currentGroup)
                    {
                        currentGroup = g;
                        Console.WriteLine($"\n--- {g} ---");
                    }
                }         
                Console.WriteLine($"  {i + 1,3}. {unit.Name,-25} | Ур: {unit.Level,3} | Доход: {unit.Yield,6} | Продажа: {unit.SalePrice}");
            }
        }

        void PrintCatalogUnits(List<ShopUnitDto> display, string groupBy)
        {
            string currentGroup = null;

            for (int i = 0; i < display.Count; i++)
            {
                var unit = display[i];

                if (groupBy != null)
                {
                    string group = groupBy == "Race" ? unit.Race : unit.Rank;

                    if (group != currentGroup)
                    {
                        Console.WriteLine($"\n--- {group} ---");
                        currentGroup = group;
                    }
                }

                string mark = unit.IsOwned ? " [Куплено]" : "";

                Console.WriteLine(
                    $"  {i + 1,3}. {unit.Name,-25} | Ур: {unit.Level,3} | " +
                    $"Доход: {unit.Yield,6} | Цена: {unit.Price}{mark}");
            }
        }

        string ChooseSort()
        {
            BeginScreen("СОРТИРОВКА");
            Console.WriteLine("1. По имени");
            Console.WriteLine("2. По уровню");
            Console.WriteLine("3. По доходу");
            Console.WriteLine("4. По цене");
            Console.WriteLine("0. Отмена");
            Console.Write("\nВыбор: ");
            switch (ReadLineLive())
            {
                case "1": return "Name";
                case "2": return "Level";
                case "3": return "Yield";
                case "4": return "Price";
                default: return null;
            }
        }

        string ChooseGroup()
        {
            BeginScreen("ГРУППИРОВКА");
            Console.WriteLine("1. По расе");
            Console.WriteLine("2. По рангу");
            Console.WriteLine("0. Отмена");
            Console.Write("\nВыбор: ");
            switch (ReadLineLive())
            {
                case "1": return "Race";
                case "2": return "Rank";
                default: return null;
            }
        }

        int ReadIntMin(string prompt, int min)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLineLive(), out int v) && v >= min)
                    return v;
                Console.WriteLine($"Ошибка: нужно целое число >= {min}.");
            }
        }

        T ReadEnum<T>(string label) where T : struct, Enum
        {
            string options = string.Join(", ", Enum.GetNames(typeof(T)));
            while (true)
            {
                Console.Write($"{label} ({options}): ");
                if (Enum.TryParse<T>(ReadLineLive(), true, out var r) && Enum.IsDefined(typeof(T), r))
                    return r;
                Console.WriteLine($"Ошибка: неверное значение. Доступные: {options}");
            }
        }
    }
}