using System.Globalization;
using System.Text;

namespace Tyuiu.BazilevichAV.Sprint7.Task0.V10.Lib
{
    public class DataService
    {
        private readonly string _dateFormat = "yyyy-MM-dd";

        public class Owner_BAV //модели данных (сущность с данными)
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public decimal Capital { get; set; }
        }

        public class Store_BAV
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public int OwnerId { get; set; }

        }

        public class Supplier_BAV
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public double SupplyCost { get; set; }
            public int StoreId { get; set; }
        }
        
        public List<Owner_BAV> LoadOwners(string path) // методы загрузки данных из файла
        {
            var result = new List<Owner_BAV>();

            if (!File.Exists(path))
                return result;

            var lines = File.ReadAllLines(path);
            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');

                result.Add(new Owner_BAV
                {
                    Id = int.Parse(parts[0]),
                    FullName = parts[1],
                    Address = parts[2],
                    Phone = parts[3],
                    Capital = decimal.Parse(parts[4])
                });
            }

            return result;
        }

        public List<Store_BAV> LoadStores(string path)
        {
            var stores = new List<Store_BAV>();
            if (!File.Exists(path)) return stores;

            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');
                if (values.Length >= 5)
                {
                    var store = new Store_BAV
                    {
                        Id = int.Parse(values[0]),
                        Name = values[1],
                        Address = values[2],
                        Phone = values[3],
                        OwnerId = int.Parse(values[4])
                    };
                    stores.Add(store);
                }
            }
            return stores;
        }

        public List<Supplier_BAV> LoadSuppliers(string path)
        {
            var suppliers = new List<Supplier_BAV>();
            if (!File.Exists(path)) return suppliers;

            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');
                if (values.Length >= 6)
                {
                    var supplier = new Supplier_BAV
                    {
                        Id = int.Parse(values[0]),
                        FullName = values[1],
                        Address = values[2],
                        Phone = values[3],
                        SupplyCost = double.Parse(values[4], CultureInfo.InvariantCulture),
                        StoreId = int.Parse(values[5])
                    };
                    suppliers.Add(supplier);
                }
            }
            return suppliers;
        }

        public void SaveOwners(List<Owner_BAV> owners, string path) // методы сохранения данных
        {
            var lines = new List<string> /*создание заголовка*/
            {
                "Id,FullName,Address,Phone,Capital"
            };

            lines.AddRange(owners.Select(o => /*преобразуем данные*/
                $"{o.Id},{o.FullName},{o.Address},{o.Phone},{o.Capital}"
            ));

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public void SaveStores(List<Store_BAV> stores, string path)
        {
            var lines = new List<string> { "Id,Name,Address,Phone,OwnerId" };
            lines.AddRange(stores.Select(s =>
                $"{s.Id},{s.Name},{s.Address},{s.Phone},{s.OwnerId}"));
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public void SaveSuppliers(List<Supplier_BAV> suppliers, string path)
        {
            var lines = new List<string> { "Id,FullName,Address,Phone,SupplyCost,StoreId" };
            lines.AddRange(suppliers.Select(s =>
                $"{s.Id},{s.FullName},{s.Address},{s.Phone},{s.SupplyCost.ToString(CultureInfo.InvariantCulture)},{s.StoreId}"));
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
    }
}