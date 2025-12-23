using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.BazilevichAV.Sprint7.Task0.V10.Lib;
using static Tyuiu.BazilevichAV.Sprint7.Task0.V10.Lib.DataService;


namespace Tyuiu.BazilevichAV.Sprint7.Task0.V10
{
    public partial class MainForm : Form // автоматическая синхронизация с файлами
    {
        private readonly DataService dataService = new DataService();

        private BindingList<Owner_BAV> owners;
        private const string OwnersPath = @"C:\DataSprint7\owners.csv";

        private bool isOwnerEditMode = false;
        private Owner_BAV currentOwner = null;

        private BindingList<Store_BAV> stores;
        private const string StoresPath = @"C:\DataSprint7\stores.csv";

        private BindingList<Supplier_BAV> suppliers;
        private const string SuppliersPath = @"C:\DataSprint7\suppliers.csv";
        private Supplier_BAV currentEditingSupplier;

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e) // инициализация и загрузка формы
        {
            InitializeSortTab();
            LoadSortTab();

            comboBoxChartType_BAV.Items.Clear();
            comboBoxChartType_BAV.Items.AddRange(new string[] { "Гистограмма", "Круговая", "Линейная" });
            comboBoxChartType_BAV.SelectedIndex = 0;

            var ownerList = dataService.LoadOwners(OwnersPath);
            owners = new BindingList<Owner_BAV>(ownerList);

            dataGridViewOwners_BAV.AutoGenerateColumns = true;
            dataGridViewOwners_BAV.DataSource = owners;

            dataGridViewOwners_BAV.Columns["Id"].Visible = false;
            dataGridViewOwners_BAV.Columns["FullName"].HeaderText = "ФИО";
            dataGridViewOwners_BAV.Columns["Address"].HeaderText = "Адрес";
            dataGridViewOwners_BAV.Columns["Phone"].HeaderText = "Телефон";
            dataGridViewOwners_BAV.Columns["Capital"].HeaderText = "Капитал";

            UpdateOwnerCount();

            var storeList = dataService.LoadStores(StoresPath);
            stores = new BindingList<Store_BAV>(storeList);

            dataGridViewStores_BAV.AutoGenerateColumns = true;
            dataGridViewStores_BAV.DataSource = stores;

            // Настройка заголовков
            dataGridViewStores_BAV.Columns["Id"].Visible = false;
            dataGridViewStores_BAV.Columns["Name"].HeaderText = "Название";
            dataGridViewStores_BAV.Columns["Address"].HeaderText = "Адрес";
            dataGridViewStores_BAV.Columns["Phone"].HeaderText = "Телефон";

            UpdateStoreCount();

            var supplierList = dataService.LoadSuppliers(SuppliersPath);
            suppliers = new BindingList<Supplier_BAV>(supplierList);

            dataGridViewSuppliers_BAV.AutoGenerateColumns = true;
            dataGridViewSuppliers_BAV.DataSource = suppliers;

            // Настройка заголовков
            dataGridViewSuppliers_BAV.Columns["Id"].Visible = false;
            dataGridViewSuppliers_BAV.Columns["FullName"].HeaderText = "ФИО";
            dataGridViewSuppliers_BAV.Columns["Address"].HeaderText = "Адрес";
            dataGridViewSuppliers_BAV.Columns["Phone"].HeaderText = "Телефон";
            dataGridViewSuppliers_BAV.Columns["SupplyCost"].HeaderText = "Стоимость поставки";
            dataGridViewSuppliers_BAV.Columns["StoreId"].HeaderText = "Магазин";

            // Настройка ComboBox магазинов
            comboBoxSupplierStore_BAV.DataSource = stores;
            comboBoxSupplierStore_BAV.DisplayMember = "Name";
            comboBoxSupplierStore_BAV.ValueMember = "Id";

            UpdateSupplierCount();
        }

        private void ClearOwnerFields() /*очистка полей */
        {
            textBoxOwnerFullName_BAV.Text = "";
            textBoxOwnerAddress_BAV.Text = "";
            textBoxOwnerPhone_BAV.Text = "";
            textBoxOwnerCapital_BAV.Text = "";
        }

        private void FillOwnerFields(Owner_BAV owner) /*заполнение полей */
        {
            textBoxOwnerFullName_BAV.Text = owner.FullName;
            textBoxOwnerAddress_BAV.Text = owner.Address;
            textBoxOwnerPhone_BAV.Text = owner.Phone;
            textBoxOwnerCapital_BAV.Text = owner.Capital.ToString();
        }

        private void ClearStoreFields() /*очистка полей */
        {
            textBoxStoreName_BAV.Text = "";
            textBoxStoreAddress_BAV.Text = "";
            textBoxStorePhone_BAV.Text = "";

            if (comboBoxStoreOwner_BAV.DataSource != null && comboBoxStoreOwner_BAV.Items.Count > 0)
            {
                comboBoxStoreOwner_BAV.SelectedIndex = 0;
            }
        }

        private void FillStoreFields(Store_BAV store) /*заполнение полей */
        {
            textBoxStoreName_BAV.Text = store.Name;
            textBoxStoreAddress_BAV.Text = store.Address;
            textBoxStorePhone_BAV.Text = store.Phone;
        }

        private bool ValidateStoreFields() /*проверка что все поля заполнены*/
        {
            if (string.IsNullOrWhiteSpace(textBoxStoreName_BAV.Text))
            {
                MessageBox.Show("Введите название магазина!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxStoreAddress_BAV.Text))
            {
                MessageBox.Show("Введите адрес!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxStorePhone_BAV.Text))
            {
                MessageBox.Show("Введите телефон!");
                return false;
            }
            return true;
        }
        private void ClearSupplierFields() /*очистка полей */
        {
            textBoxSupplierFullName_BAV.Text = "";
            textBoxSupplierAddress_BAV.Text = "";
            textBoxSupplierPhone_BAV.Text = "";
            textBoxSupplierCost_BAV.Text = "";

            if (comboBoxSupplierStore_BAV.DataSource != null && comboBoxSupplierStore_BAV.Items.Count > 0)
                comboBoxSupplierStore_BAV.SelectedIndex = 0; // первый магазин
        }

        private void FillSupplierFields(Supplier_BAV supplier) /*заполнение полей */
        {
            textBoxSupplierFullName_BAV.Text = supplier.FullName;
            textBoxSupplierAddress_BAV.Text = supplier.Address;
            textBoxSupplierPhone_BAV.Text = supplier.Phone;
            textBoxSupplierCost_BAV.Text = supplier.SupplyCost.ToString(CultureInfo.InvariantCulture);

            comboBoxSupplierStore_BAV.SelectedValue = supplier.StoreId;
        }
        private bool ValidateSupplierFields() /*проверка что все поля заполнены*/
        {
            if (string.IsNullOrWhiteSpace(textBoxSupplierFullName_BAV.Text))
            {
                MessageBox.Show("Введите ФИО поставщика!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxSupplierAddress_BAV.Text))
            {
                MessageBox.Show("Введите адрес!");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxSupplierPhone_BAV.Text))
            {
                MessageBox.Show("Введите телефон!");
                return false;
            }
            if (!double.TryParse(textBoxSupplierCost_BAV.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                MessageBox.Show("Стоимость поставки должна быть числом!");
                return false;
            }
            return true;
        }

        private void UpdateOwnerCount() /* обновление счетчиков*/
        {
            labelOwnersCount_BAV.Text = $"Количество владельцев: {owners.Count}";
        }
        private void UpdateStoreCount()
        {
            labelStoresCount_BAV.Text = $"Количество магазинов: {stores.Count}";
        }
        private void UpdateSupplierCount()
        {
            labelSuppliersCount_BAV.Text = $"Количество поставщиков: {suppliers.Count}";
        }

        private BindingList<Owner_BAV> searchOwners;


        private void InitializeSortTab() /*поиск\выпадающий список */
        {
            comboBoxSearchField_BAV.Items.Clear();
            comboBoxSearchField_BAV.Items.AddRange(new string[]
            {
                "Капитал (убыв.)",
                "Капитал (возр.)"
            });
            comboBoxSearchField_BAV.SelectedIndex = 0;
        }

        private void LoadSortTab() /*поиск\загрузка данных владельца */
        {
            if (owners == null)
            {
                var ownerList = dataService.LoadOwners(OwnersPath);
                owners = new BindingList<Owner_BAV>(ownerList);
            }

            searchOwners = new BindingList<Owner_BAV>(owners.ToList());

            dataGridViewSearchResults_BAV.AutoGenerateColumns = true;
            dataGridViewSearchResults_BAV.DataSource = searchOwners;

            dataGridViewSearchResults_BAV.Columns["Id"].Visible = false;
            dataGridViewSearchResults_BAV.Columns["FullName"].HeaderText = "ФИО";
            dataGridViewSearchResults_BAV.Columns["Address"].HeaderText = "Адрес";
            dataGridViewSearchResults_BAV.Columns["Phone"].HeaderText = "Телефон";
            dataGridViewSearchResults_BAV.Columns["Capital"].HeaderText = "Капитал";

            labelSearchResults_BAV.Text = $"Найдено владельцев: {searchOwners.Count}";
        }

        private void UpdateStats() /*вызываем статистику*/
        {
            UpdateOwnerStats();
            UpdateStoreStats();
            UpdateSupplierStats();
        }

        private void UpdateOwnerStats() /*считаем статистику*/
        {
            if (owners == null || owners.Count == 0)
            {
                textBoxOwnerStats_BAV.Text = "Нет данных о владельцах.";
                return;
            }

            int totalOwners = owners.Count;
            decimal avgCapital = owners.Average(o => o.Capital);
            decimal maxCapital = owners.Max(o => o.Capital);
            decimal minCapital = owners.Min(o => o.Capital);

            textBoxOwnerStats_BAV.Text = $"Всего владельцев: {totalOwners}\r\n" +
                                         $"Средний капитал: {avgCapital:F2}\r\n" +
                                         $"Максимальный капитал: {maxCapital:F2}\r\n" +
                                         $"Минимальный капитал: {minCapital:F2}";
        }

        private void UpdateStoreStats()
        {
            if (stores == null || stores.Count == 0)
            {
                textBoxStoreStats_BAV.Text = "Нет данных о магазинах.";
                return;
            }

            int totalStores = stores.Count;
            double avgStoresPerOwner = stores.GroupBy(s => s.OwnerId).Average(g => g.Count());

            textBoxStoreStats_BAV.Text = $"Всего магазинов: {totalStores}\r\n" +
                                         $"Среднее количество магазинов на владельца: {avgStoresPerOwner:F2}";
        }

        private void UpdateSupplierStats()
        {
            if (suppliers == null || suppliers.Count == 0)
            {
                textBoxSupplierStats_BAV.Text = "Нет данных о поставщиках.";
                return;
            }

            int totalSuppliers = suppliers.Count;
            double avgCost = suppliers.Average(s => s.SupplyCost);
            double maxCost = suppliers.Max(s => s.SupplyCost);
            double minCost = suppliers.Min(s => s.SupplyCost);

            textBoxSupplierStats_BAV.Text = $"Всего поставщиков: {totalSuppliers}\r\n" +
                                            $"Средняя стоимость поставки: {avgCost:F2}\r\n" +
                                            $"Максимальная стоимость: {maxCost:F2}\r\n" +
                                            $"Минимальная стоимость: {minCost:F2}";
        }

        private void buttonSearch_BAV_Click(object sender, EventArgs e)
        {
            string query = textBoxSearch_BAV.Text.Trim().ToLower();

            var filtered = string.IsNullOrWhiteSpace(query)
                ? owners.ToList()
                : owners.Where(o => o.FullName.ToLower().Contains(query)).ToList();

            string sortField = comboBoxSearchField_BAV.SelectedItem?.ToString() ?? "";
            switch (sortField)
            {
                case "Капитал (убыв.)":
                    filtered = filtered.OrderByDescending(o => o.Capital).ToList();
                    break;
                case "Капитал (возр.)":
                    filtered = filtered.OrderBy(o => o.Capital).ToList();
                    break;
            }

            dataGridViewSearchResults_BAV.DataSource = new BindingList<Owner_BAV>(filtered);
            labelSearchResults_BAV.Text = $"Найдено владельцев: {filtered.Count}";
        }

        private void buttonResetSearch_BAV_Click(object sender, EventArgs e)
        {
            textBoxSearch_BAV.Text = "";
            comboBoxSearchField_BAV.SelectedIndex = 0;
            dataGridViewSearchResults_BAV.DataSource = new BindingList<Owner_BAV>(owners.ToList());
            labelSearchResults_BAV.Text = $"Найдено владельцев: {owners.Count}";
        }

        private void buttonRefreshStats_BAV_Click(object sender, EventArgs e)
        {
            UpdateStats();
        }

        private void buttonExportStats_BAV_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовый файл (*.txt)|*.txt";
                sfd.FileName = "Статистика.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();

                    sb.AppendLine("=== Владельцы ===");
                    sb.AppendLine(textBoxOwnerStats_BAV.Text);
                    sb.AppendLine();

                    sb.AppendLine("=== Магазины ===");
                    sb.AppendLine(textBoxStoreStats_BAV.Text);
                    sb.AppendLine();

                    sb.AppendLine("=== Поставщики ===");
                    sb.AppendLine(textBoxSupplierStats_BAV.Text);

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Статистика успешно сохранена!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void buttonBuildChart_BAV_Click(object sender, EventArgs e)
        {
            chartStats_BAV.Series.Clear();
            chartStats_BAV.Titles.Clear();

            string chartTypeText = comboBoxChartType_BAV.SelectedItem?.ToString() ?? "Гистограмма";

            var series = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                ChartType = chartTypeText switch
                {
                    "Гистограмма" => System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
                    "Круговая" => System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie,
                    "Линейная" => System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line,
                    _ => System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column
                },
                IsValueShownAsLabel = true,
                IsXValueIndexed = true,
                XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.String
            };

            series.Name = "Капитал владельцев";

            foreach (var owner in owners)
            {
                series.Points.AddXY(owner.FullName, owner.Capital);
            }

            chartStats_BAV.Titles.Add("Капитал владельцев");

            chartStats_BAV.Series.Add(series);
            chartStats_BAV.Invalidate();
        }

        private void buttonOwnerSave_BAV_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(textBoxOwnerCapital_BAV.Text, out decimal capital))
            {
                MessageBox.Show("Капитал должен быть числом");
                return;
            }

            if (isOwnerEditMode && currentOwner != null)
            {
                currentOwner.FullName = textBoxOwnerFullName_BAV.Text;
                currentOwner.Address = textBoxOwnerAddress_BAV.Text;
                currentOwner.Phone = textBoxOwnerPhone_BAV.Text;
                currentOwner.Capital = capital;
            }
            else
            {
                int newId = owners.Count > 0 ? owners.Max(o => o.Id) + 1 : 1;

                owners.Add(new Owner_BAV
                {
                    Id = newId,
                    FullName = textBoxOwnerFullName_BAV.Text,
                    Address = textBoxOwnerAddress_BAV.Text,
                    Phone = textBoxOwnerPhone_BAV.Text,
                    Capital = capital
                });
            }

            dataService.SaveOwners(owners.ToList(), OwnersPath);
            dataGridViewOwners_BAV.Refresh();

            groupBoxOwnerEdit_BAV.Enabled = false;
            ClearOwnerFields();
        }

        private void buttonOwnerCancel_BAV_Click(object sender, EventArgs e)
        {
            groupBoxOwnerEdit_BAV.Enabled = false;
            ClearOwnerFields();
            currentOwner = null;
        }

        private Store_BAV currentEditingStore;

        private void buttonSaveStore_BAV_Click(object sender, EventArgs e)
        {
            if (!ValidateStoreFields()) return;

            if (currentEditingStore == null)
            {
                int newId = stores.Count > 0 ? stores.Max(s => s.Id) + 1 : 1;
                var store = new Store_BAV
                {
                    Id = newId,
                    Name = textBoxStoreName_BAV.Text.Trim(),
                    Address = textBoxStoreAddress_BAV.Text.Trim(),
                    Phone = textBoxStorePhone_BAV.Text.Trim(),
                    OwnerId = (int)comboBoxStoreOwner_BAV.SelectedValue
                };
                stores.Add(store);
            }
            else
            {
                currentEditingStore.Name = textBoxStoreName_BAV.Text.Trim();
                currentEditingStore.Address = textBoxStoreAddress_BAV.Text.Trim();
                currentEditingStore.Phone = textBoxStorePhone_BAV.Text.Trim();
                currentEditingStore.OwnerId = (int)comboBoxStoreOwner_BAV.SelectedValue;
                dataGridViewStores_BAV.Refresh();
            }

            dataService.SaveStores(stores.ToList(), StoresPath);
            groupBoxStoreEdit_BAV.Enabled = false;
            ClearStoreFields();
            UpdateStoreCount();
        }

        private void buttonCancelStore_BAV_Click(object sender, EventArgs e)
        {
            ClearStoreFields();
            groupBoxStoreEdit_BAV.Enabled = false;
        }

        private void buttonAddStore_BAV_Click(object sender, EventArgs e)
        {
            groupBoxStoreEdit_BAV.Enabled = true;

            comboBoxStoreOwner_BAV.DataSource = owners;
            comboBoxStoreOwner_BAV.DisplayMember = "FullName";
            comboBoxStoreOwner_BAV.ValueMember = "Id";

            ClearStoreFields();
            currentEditingStore = null;
        }

        private void buttonEditStore_BAV_Click(object sender, EventArgs e)
        {
            if (dataGridViewStores_BAV.CurrentRow == null) return;

            var selectedStore = dataGridViewStores_BAV.CurrentRow.DataBoundItem as Store_BAV;
            if (selectedStore == null) return;

            groupBoxStoreEdit_BAV.Enabled = true;

            comboBoxStoreOwner_BAV.DataSource = owners;
            comboBoxStoreOwner_BAV.DisplayMember = "FullName";
            comboBoxStoreOwner_BAV.ValueMember = "Id";

            FillStoreFields(selectedStore);

            comboBoxStoreOwner_BAV.SelectedValue = selectedStore.OwnerId;

            currentEditingStore = selectedStore;
        }

        private void buttonDeleteStore_BAV_Click(object sender, EventArgs e)
        {
            if (dataGridViewStores_BAV.CurrentRow == null) return;

            var selectedStore = dataGridViewStores_BAV.CurrentRow.DataBoundItem as Store_BAV;
            if (selectedStore == null) return;

            var confirm = MessageBox.Show($"Удалить магазин {selectedStore.Name}?",
                                          "Подтверждение",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                stores.Remove(selectedStore);
                dataService.SaveStores(stores.ToList(), StoresPath);
                UpdateStoreCount();
            }
        }

        private void buttonAddOwner_BAV_Click(object sender, EventArgs e)
        {
            ClearOwnerFields();
            groupBoxOwnerEdit_BAV.Enabled = true;

            isOwnerEditMode = false;
            currentOwner = null;
        }

        private void buttonEditOwner_BAV_Click(object sender, EventArgs e)
        {
            if (dataGridViewOwners_BAV.CurrentRow == null)
                return;

            currentOwner = dataGridViewOwners_BAV.CurrentRow.DataBoundItem as Owner_BAV;
            if (currentOwner == null)
                return;

            FillOwnerFields(currentOwner);
            groupBoxOwnerEdit_BAV.Enabled = true;

            isOwnerEditMode = true;
        }

        private void buttonDeleteOwner_BAV_Click(object sender, EventArgs e)
        {
            if (dataGridViewOwners_BAV.CurrentRow == null)
                return;

            var owner = dataGridViewOwners_BAV.CurrentRow.DataBoundItem as Owner_BAV;
            if (owner == null)
                return;

            bool hasStores = stores.Any(s => s.OwnerId == owner.Id);
            if (hasStores)
            {
                MessageBox.Show(
                    "Нельзя удалить владельца, у которого есть магазины.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Удалить владельца {owner.FullName}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                owners.Remove(owner);
                dataService.SaveOwners(owners.ToList(), OwnersPath);
                UpdateOwnerCount();
            }
        }

        private void buttonSaveSupplier_BAV_Click(object sender, EventArgs e)
        {
            if (!ValidateSupplierFields()) return;

            string fullName = textBoxSupplierFullName_BAV.Text.Trim();
            double supplyCost = double.Parse(textBoxSupplierCost_BAV.Text, CultureInfo.InvariantCulture);

            if (currentEditingSupplier == null) // новый поставщик
            {
                int newId = suppliers.Count > 0 ? suppliers.Max(s => s.Id) + 1 : 1;
                suppliers.Add(new Supplier_BAV
                {
                    Id = newId,
                    FullName = fullName,
                    Address = textBoxSupplierAddress_BAV.Text.Trim(),
                    Phone = textBoxSupplierPhone_BAV.Text.Trim(),
                    SupplyCost = supplyCost,
                    StoreId = (int)comboBoxSupplierStore_BAV.SelectedValue
                });
            }
            else // редактирование
            {
                currentEditingSupplier.FullName = fullName;
                currentEditingSupplier.Address = textBoxSupplierAddress_BAV.Text.Trim();
                currentEditingSupplier.Phone = textBoxSupplierPhone_BAV.Text.Trim();
                currentEditingSupplier.SupplyCost = supplyCost;
                currentEditingSupplier.StoreId = (int)comboBoxSupplierStore_BAV.SelectedValue;
                dataGridViewSuppliers_BAV.Refresh();
            }

            dataService.SaveSuppliers(suppliers.ToList(), SuppliersPath);
            groupBoxSupplierEdit_BAV.Enabled = false;
            ClearSupplierFields();
            UpdateSupplierCount();
        }

        private void buttonCancelSupplier_BAV_Click(object sender, EventArgs e)
        {
            groupBoxSupplierEdit_BAV.Enabled = false;
            ClearSupplierFields();
            currentEditingSupplier = null;
        }

        private void buttonAddSupplier_BAV_Click(object sender, EventArgs e)
        {
            groupBoxSupplierEdit_BAV.Enabled = true;
            ClearSupplierFields();
            currentEditingSupplier = null;
        }

        private void buttonEditSupplier_BAV_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers_BAV.CurrentRow == null) return;

            var supplier = dataGridViewSuppliers_BAV.CurrentRow.DataBoundItem as Supplier_BAV;
            if (supplier == null) return;

            groupBoxSupplierEdit_BAV.Enabled = true;
            FillSupplierFields(supplier);
            currentEditingSupplier = supplier;
        }

        private void buttonDeleteSupplier_BAV_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers_BAV.CurrentRow == null) return;

            var supplier = dataGridViewSuppliers_BAV.CurrentRow.DataBoundItem as Supplier_BAV;
            if (supplier == null) return;

            var confirm = MessageBox.Show($"Удалить поставщика {supplier.FullName}?",
                                          "Подтверждение",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                suppliers.Remove(supplier);
                dataService.SaveSuppliers(suppliers.ToList(), SuppliersPath);
                UpdateSupplierCount();
            }
        }
    }
}
