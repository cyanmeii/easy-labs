using NekoModel;

namespace NekoDAL
{
    /// <summary>
    /// Обобщённый интерфейс, определяющий стандартные CRUD-операции
    /// Нужен для работы с EFС, чтобы внедрять зависимости в бизнес-логику
    /// </summary>
    /// <typeparam name="T">класс, реализующий IDomainObject</typeparam>
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Добавляет новую сущность в репозиторий
        /// </summary>
        /// <param name="entity">сущность</param>
        /// <returns>обновление списка</returns>
        T Add(T entity);

        /// <summary>
        /// Удаляет сущность по её ID
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>успех/неудача операции</returns>
        bool Delete(int id);

        /// <summary>
        /// Возвращает все сущности типа... типа типа... типа. я устала это прописывать.
        /// </summary>
        /// <returns>список сущностей</returns>
        List<T> ReadAll();

        /// <summary>
        /// Возвращает сущность по её ID
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>сведения о сущности</returns>
        T ReadById(int id);

        /// <summary>
        /// Обновляет сведения о сущности
        /// </summary>
        /// <param name="entity">сущность</param>
        /// <returns>успех/неудача</returns>
        bool Update(T entity);
    }
}
