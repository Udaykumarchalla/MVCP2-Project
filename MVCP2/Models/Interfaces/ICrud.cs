namespace MVCP2.Models.Interfaces
{
    public interface ICrud<T> where T : class
    {
        public Task<T>? Get(int id);
        public Task<List<T>> GetAll();
        public Task Delete(int id);
        public Task Update(T entity);
        public Task Create(T entity);
    }
}
