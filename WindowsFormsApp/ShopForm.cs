using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using Shared;

namespace WindowsFormsApp
{
    public partial class ShopForm : Form, IShopView
    {
        private IReadOnlyList<ShopUnitDto> catalog = Array.Empty<ShopUnitDto>();
        private readonly SoundPlayer _buySound = new SoundPlayer(Properties.Resources.buy_1);
        internal IReadOnlyList<ShopUnitDto> ShownEntities;
        protected Action ListViewOut;
        protected List<string> EntityPropNames = new List<string>() { "Name", "Yield", "Price" };
        protected List<string> GroupByNames = new List<string>() { "Race", "Rank" };

        /// <summary>
        /// Событие для уведомления об изменении магазина. В текущей реализации форма его не вызывает.
        /// </summary>
        public event Action OnChanged;
        /// <summary>
        /// Передаёт идентификатор юнита каталога, которого игрок хочет купить.
        /// </summary>
        public event Action<Guid> BuyRequest;
        /// <summary>
        /// Передаёт название расы, выбранной для генерации нового юнита каталога.
        /// </summary>
        public event Action<string> AddRandomRequest;
        /// <summary>
        /// Передаёт идентификатор юнита для удаления из каталога.
        /// </summary>
        public event Action<Guid> RemoveRequest;
        /// <summary>
        /// Передаёт запрос на изменение базового дохода и цены выбранного юнита каталога.
        /// </summary>
        public event Action<EditUnitDto> EditRequest; 

        /// <summary>
        /// Создаёт окно магазина и заполняет варианты сортировки и группировки каталога.
        /// </summary>
        public ShopForm()
        {
            InitializeComponent();

#if DEBUG
            button_Info.Visible = true;
            button_Remove.Visible = true;
#endif

            for (int i = 0; i < EntityPropNames.Count; i++)
            {
                comboBox_SortBy.Items.Add(EntityPropNames[i]);
            }

            for (int i = 0; i < GroupByNames.Count; i++)
            {
                comboBox_GroupBy.Items.Add(GroupByNames[i]);
            }
        }

        /// <summary>
        /// Заполняет список рас для добавления случайного юнита.
        /// </summary>
        /// <param name="raceNames">Названия рас, доступные для выбора.</param>
        public void SetAvailableRaces(string[] raceNames)
        {
            comboBox_AddRandom.Items.Clear();
            comboBox_AddRandom.Items.AddRange(raceNames);
        }
        /// <summary>
        /// Отображает остаток золота и текущую стоимость добавления случайного юнита.
        /// </summary>
        /// <param name="balanceDto">Текущий запас золота и стоимость генерации юнита для магазина.</param>
        public void ShowBalance(ShopBalanceDto balanceDto)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<ShopBalanceDto>(ShowBalance), balanceDto);
                return;
            }

            label_Gold.Text = $"{balanceDto.Gold}";
            button_AddRandom.Text = $"Add Random\n({balanceDto.RandomUnitCost})";
        }
        /// <summary>
        /// Обновляет каталог магазина и отображает его с учётом выбранных настроек списка.
        /// </summary>
        /// <param name="units">Записи каталога с характеристиками юнитов и признаком их наличия в армии.</param>
        public void ShowCatalog(IReadOnlyList<ShopUnitDto> units)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<IReadOnlyList<ShopUnitDto>>(ShowCatalog), units);
                return;
            }

            catalog = units;
            RedrawListView();
        }
        /// <summary>
        /// Воспроизводит звук успешной покупки или добавления случайного юнита в магазин.
        /// </summary>
        public void PurchaseSuccess()
        {
            _buySound.Play();
        }
        /// <summary>
        /// Показывает игроку сообщение об ошибке операции в магазине.
        /// </summary>
        /// <param name="msg">Текст ошибки операции в магазине.</param>
        public void PurchaseError(string msg)
        {
            MessageBox.Show(msg, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        /// <summary>
        /// Обновляет форму
        /// </summary>
        internal void RedrawForm()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RedrawForm));
                return;
            }

            RedrawListView();
        }
        /// <summary>
        /// Обновляет ListView в зависимости от выбранных сортировки и группировки
        /// </summary>
        public void RedrawListView()
        {
            IReadOnlyList<ShopUnitDto> entities = catalog;

            if (checkBox_HideB.Checked)
            {
                entities = entities.Where(unit => !unit.IsOwned).ToList();
            }

            switch (comboBox_SortBy.SelectedItem)
            {
                case "Name":
                    entities = entities.OrderBy(e => e.Name).ToList();
                    break;
                case "Yield":
                    entities = entities.OrderBy(e => e.Yield).ToList();
                    break;
                case "Price":
                    entities = entities.OrderBy(e => e.Price).ToList();
                    break;
                default:
                    break;
            }
            if (checkBox_SortedInverse.Checked)
            {
                entities = entities.Reverse().ToList();
            }
            ShownEntities = entities;
            listView_main.Groups.Clear();
            listView_main.Items.Clear();

            if (checkBox_Group.Checked && comboBox_GroupBy.SelectedItem != null)
            {
                ListViewOut = ShowListViewGrouped;
            }
            else
            {
                ListViewOut = ShowListView;
            }

            ListViewOut();
        }
        protected void ShowListView()
        {
            foreach (var unit in ShownEntities)
            {
                var item = new ListViewItem(unit.Name)
                {
                    Tag = unit.Id
                };
                if (unit.IsOwned)
                {
                    item.BackColor = Color.LightGreen;
                }
                item.SubItems.Add(unit.Yield.ToString());
                item.SubItems.Add(unit.Price.ToString());
                listView_main.Items.Add(item);
            }
        }

        protected void ShowListViewGrouped()
        {
            IEnumerable<IGrouping<string, ShopUnitDto>> grouped;
            if (comboBox_GroupBy.SelectedItem.ToString() == "Race")
            {
                grouped = ShownEntities.GroupBy(p => p.Race.ToString());
            }
            else if (comboBox_GroupBy.SelectedItem.ToString() == "Rank")
            {
                grouped = ShownEntities.GroupBy(p => p.Rank.ToString());
            }
            else
            {
                return;
            }

            foreach (var group in grouped)
            {
                var listGroup = new ListViewGroup(group.Key, HorizontalAlignment.Left);
                listView_main.Groups.Add(listGroup);

                foreach (var unit in group)
                {
                    var item = new ListViewItem(unit.Name, listGroup)
                    {
                        Tag = unit.Id
                    };
                    if (unit.IsOwned)
                    {
                        item.BackColor = Color.LightGreen;
                    }
                    item.SubItems.Add(unit.Yield.ToString());
                    item.SubItems.Add(unit.Price.ToString());
                    listView_main.Items.Add(item);
                }
            }
        }

        private void OnEditorApply(EditUnitDto changes)
        {
            EditRequest?.Invoke(changes);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void button_Info_Click(object sender, EventArgs e)
        {
            var SelectedItems = listView_main.SelectedItems;
            if (SelectedItems.Count == 0) return;
            if (SelectedItems.Count > 1)
            {
                MessageBox.Show("Choose one unit.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Guid unitId = (Guid)SelectedItems[0].Tag;
            var unit = ShownEntities.FirstOrDefault(item => item.Id == unitId);

            if (unit == null)
                return;

            var data = new EditUnitDto(unit.Id, unit.BaseYield, unit.Price);

            using (var editor = new EditForm(data))
            {
                editor.ApplyRequest += OnEditorApply;
                editor.ShowDialog(this);
            }
        }

        #region funcbutton
        //private void Func_Button_Click(object sender, EventArgs e)
        //{
        //    var SelectedItems = listView_main.SelectedItems;
        //    if (SelectedItems.Count == 0) return;
        //    if (SelectedItems.Count > 1)
        //    {
        //        MessageBox.Show("Выберите в списке одну сущность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        return;
        //    }
        //    int SelectedIndex = SelectedItems[0].Index;

        //    Entity selectedEntity = ShownEntities[SelectedIndex];
        //    if (logic.GetEntityMethodNames(logic.GetEntityIndex(selectedEntity)).Any())
        //    {
        //        using (FuncForm form = new FuncForm(logic, selectedEntity))
        //        {
        //            form.ShowDialog();
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Для выбранной сущности нет доступных функций.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    }
        //}
        #endregion

        private void button_Remove_Click(object sender, EventArgs e)
        {
            var SelectedItems = listView_main.SelectedItems;
            if (SelectedItems.Count == 0) return;
            if (SelectedItems.Count != 1)
            {
                PurchaseError("Choose one unit.");
                return;
            }

            Guid unitId = (Guid)SelectedItems[0].Tag;
            RemoveRequest?.Invoke(unitId);

            RedrawForm();
        }

        private void comboBox_FilterValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void comboBox_FilteredBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_Filter_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_Sort_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_Group_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void checkBox_SortedInverse_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox_SortedInverse.Checked)
            {
                checkBox_SortedInverse.Text = "Ascending";
            }
            else
            {
                checkBox_SortedInverse.Text = "Descending";
            }
            RedrawForm();
        }

        private void comboBox_GroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void comboBox_SortedBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void comboBox_SortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }

        private void button_Buy_Click(object sender, EventArgs e)
        {
            var selectedItems = listView_main.SelectedItems;

            if (selectedItems.Count > 1)
            {
                MessageBox.Show("Choose one unit.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (selectedItems.Count == 0)
            {
                return;
            }

            Guid Id = (Guid)selectedItems[0].Tag;
            BuyRequest?.Invoke(Id);
        }
        private void button_AddRandom_Click(object sender, EventArgs e)
        {
            if (comboBox_AddRandom.SelectedItem == null)
            {
                MessageBox.Show("Firstly, choose a race in the list.", "Race didnt chose",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string raceName = comboBox_AddRandom.SelectedItem.ToString();
            AddRandomRequest?.Invoke(raceName);

            RedrawForm();
        }
        private void checkBox_HideB_CheckedChanged(object sender, EventArgs e)
        {
            RedrawForm();
        }
    }
}
