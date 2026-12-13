using Microsoft.EntityFrameworkCore; ///эта штука лучше и новее
using NekoModel;

namespace NekoDAL
{
    /// <summary>
    /// Обобщённая реализация репозитория на основе Entity Framework Core
    /// Реализует CRUD-операции для любого класса, наследующей IDomainObject
    /// </summary>
    /// <typeparam name="T">класс с реализациекй IDomainObject</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly DishContext _context;
        private readonly DbSet<T> _dbSet;

        /// <summary>
        /// Инициализирует репозиторий с заданным контекстом базы данных
        /// </summary>
        /// <param name="context">подключение к бд через DataContext</param>
        public EntityRepository(DishContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        /// <summary>
        /// Добавляет новую сущность в базу данных
        /// </summary>
        /// <param name="entity">Сущность, реализующая IDomainObject</param>
        /// <returns>добавленное блюдо</returns>
        public T Add(T entity)
        {
            var added = _dbSet.Add(entity);
            _context.SaveChanges();
            return added.Entity;
        }

        /// <summary>
        /// Удаляет сущность из базы данных по её ID
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>успех/неудача</returns>
        public bool Delete(int id)
        {
            var existing = _dbSet.Find(id);
            if (existing == null) return false;
            _dbSet.Remove(existing);
            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// Возвращает список всех сущностей из базы данных
        /// </summary>
        /// <returns>список всех сущностей</returns>
        public List<T> ReadAll()
        {
            return _dbSet.ToList();
        }

        /// <summary>
        /// Возвращает данные о сущности по её ID
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>Найденная сущность или null</returns>
        public T ReadById(int id)
        {
            return _dbSet.Find(id);
        }

        /// <summary>
        /// Обновляет существующую сущность в базе данных
        /// </summary>
        /// <param name="entity">Блюдо (сущность) с новыми сведениями</param>
        /// <returns>успех/неудача</returns>
        public bool Update(T entity)
        {
            var existing = _dbSet.Find(entity.ID);
            if (existing == null) return false;

            _context.Entry(existing).CurrentValues.SetValues(entity);
            _context.SaveChanges();
            return true;
        }
    }
}