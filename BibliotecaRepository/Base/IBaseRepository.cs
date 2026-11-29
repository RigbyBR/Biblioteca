using System.Linq.Expressions;
using Biblioteca.Base;

namespace BibliotecaRepository.Base
{
    public interface IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        void Create(TypeEntity entity);
        TypeEntity? ReadById(int id);
        IList<TypeEntity> ReadAll();
        IList<TypeEntity> ReadAll(Expression<Func<TypeEntity, bool>> filtro);
        void Update(TypeEntity entity);
        void Delete(int id);
        void Descartar();
    }
}
