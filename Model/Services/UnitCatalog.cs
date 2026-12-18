using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Model.Services
{
    public class UnitCatalog : IUnitCatalog
    {
        private Random rand = new Random();
        private List<string> _nameSuffixes = new List<string>()
        {
            "маг", "паладин", "чернокнижник", "бард", "кучер", "лучник", "шут", "некромант", "герой", "изгой"
        };
        private List<Entity> _units { get; } = new List<Entity>() { };
        /// <summary>
        /// Список всех юнитов каталога, доступный только для чтения.
        /// Изменять каталог можно только через <see cref="AddUnit"/> и <see cref="UpdateUnit"/>.
        /// </summary>
        public IReadOnlyList<Entity> Units => _units.AsReadOnly();
        /// <summary>Добавляет нового юнита в каталог магазина.</summary>
        /// <param name="entity">Сущность <see cref="Entity"/></param>
        public void AddUnit(Entity entity) 
        {
            _units.Add(entity);
        }
        /// <summary>
        /// Очищает каталог магазина от всех юнитов.
        /// </summary>
        public void Clear()
        {
            _units.Clear();
        }
        /// <summary>
        /// Добавляет нового юнита в каталог магазина с рандомизированными параметрами.
        /// </summary>
        /// <param name="race">Раса юнита</param>
        /// <returns>true, если юнит успешно добавлен; false в противном случае</returns>
        public bool AddUnitRandomized(Race race)
        {
            Rank[] ranks = (Rank[])Enum.GetValues(typeof(Rank));
            Rank rank = ranks[rand.Next(0, ranks.Length)];
            int baseYield, price;
            string name;
            switch(race)
            {
                case Race.Человек:
                    baseYield = rand.Next(15, 30);
                    price = rand.Next(200, 450);
                    break;

                case Race.Нежить:
                    baseYield = rand.Next(35, 75);
                    price = rand.Next(600, 1200);
                    break;

                case Race.Эльф:
                    baseYield = rand.Next(80, 160);
                    price = rand.Next(2000, 3800);
                    break;

                case Race.Небожитель:
                    baseYield = rand.Next(200, 400);
                    price = rand.Next(8000, 14000);
                    break;

                case Race.Демон:
                    baseYield = rand.Next(500, 900);
                    price = rand.Next(25000, 35000);
                    break;

                default:
                    return false;
            }
            var field = race.GetType().GetField(race.ToString());
            if (field == null) return false;

            var nameListAttr = (NameListAttribute)Attribute.GetCustomAttribute(field, typeof(NameListAttribute));
            if (nameListAttr == null || nameListAttr.Names == null || nameListAttr.Names.Length == 0) return false;

            var existingNames = new HashSet<string>(_units.Select(u => u.Name));

            var candidates = new List<string>();
            foreach (var baseName in nameListAttr.Names)
                foreach (var suffix in _nameSuffixes)
                {
                    string candidate = baseName + "-" + suffix;
                    if (!existingNames.Contains(candidate))
                        candidates.Add(candidate);
                }

            if (candidates.Count == 0) return false;

            name = candidates[rand.Next(candidates.Count)];
            _units.Add(new Entity(name, race, rank, baseYield, price));
            return true;
        }
        /// <summary>
        /// Удаляет из каталога юнита с указанным идентификатором, если он найден.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        public void RemoveUnit(Guid id)
        {
            var unit = GetUnitById(id);
            if (unit != null)
            {
                _units.Remove(unit);
            }
        }
        /// <summary>
        /// Возвращает юнита по идентификатору.
        /// Если юнита с таким id нет — возвращает null.
        /// </summary>
        /// <param name="id">ID юнита</param>
        /// <returns>Сущность Entity</returns>
        public Entity GetUnitById(Guid id) 
        {
            return _units.FirstOrDefault(g => g.Id == id);
        }
        /// <summary>
        /// Заменяет существующего юнита (по совпадению id) на обновлённого.
        /// </summary>
        /// <param name="updated">Юнит, по данным которого произойдёт обновление</param>
        /// <returns>true, если юнит найден и обновлён; иначе false.</returns>
        public bool UpdateUnit(Entity updated)
        {
            int index = _units.FindIndex(u => u.Id == updated.Id);
            if (index == -1) return false;
            _units[index] = updated;
            return true;
        }
    };   
}
