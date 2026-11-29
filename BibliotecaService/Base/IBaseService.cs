using System.Linq.Expressions;
using Biblioteca.Base;
using FluentValidation;

namespace BibliotecaService.Base
{
    public interface IBaseService<TypeEntity> where TypeEntity : BaseEntity
    {
        TypeEntity Create<TypeValidator>(TypeEntity entity)
            where TypeValidator : AbstractValidator<TypeEntity>, new();

        TypeEntity Update<TypeValidator>(TypeEntity entity)
            where TypeValidator : AbstractValidator<TypeEntity>, new();

        TypeEntity? ReadById(int id);
        IList<TypeEntity> ReadAll();
        IList<TypeEntity> ReadAll(Expression<Func<TypeEntity, bool>> filtro);
        void Delete(int id);
    }
}