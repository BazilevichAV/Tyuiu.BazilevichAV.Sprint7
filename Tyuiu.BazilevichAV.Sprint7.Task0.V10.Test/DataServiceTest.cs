using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Tyuiu.BazilevichAV.Sprint7.Task0.V10.Lib;

namespace Tyuiu.BazilevichAV.Sprint7.Task0.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly string basePath = @"C:\DataSprint7\";

        private string ownersPath => Path.Combine(basePath, "owners.csv");
        private string storesPath => Path.Combine(basePath, "stores.csv");
        private string suppliersPath => Path.Combine(basePath, "suppliers.csv");

        [TestMethod] // Проверка существует ли файл, загрузка без ошибок ,все поля заполнены
        public void LoadOwners_ShouldReturnNonEmptyList()
        {
            var service = new DataService();
            var owners = service.LoadOwners(ownersPath);

            Assert.IsNotNull(owners);
            Assert.IsTrue(owners.Count > 0, "Список владельцев пуст");
            Assert.IsTrue(owners.All(o => !string.IsNullOrEmpty(o.FullName)));
        }

        [TestMethod]
        public void LoadStores_ShouldReturnNonEmptyList()
        {
            var service = new DataService();
            var stores = service.LoadStores(storesPath);

            Assert.IsNotNull(stores);
            Assert.IsTrue(stores.Count > 0, "Список магазинов пуст");
            Assert.IsTrue(stores.All(s => s.OwnerId > 0));
        }

        [TestMethod]
        public void LoadSuppliers_ShouldReturnNonEmptyList()
        {
            var service = new DataService();
            var suppliers = service.LoadSuppliers(suppliersPath);

            Assert.IsNotNull(suppliers);
            Assert.IsTrue(suppliers.Count > 0, "Список поставщиков пуст");
            Assert.IsTrue(suppliers.All(s => !string.IsNullOrEmpty(s.FullName)));
        }
    }
}