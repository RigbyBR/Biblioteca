using System.Linq.Expressions;
using Biblioteca.Base;
using BibliotecaRepository.Base;
using FluentValidation;

namespace BibliotecaService.Base
{
    public class BaseService<TypeEntity> : IBaseService<TypeEntity> where TypeEntity : BaseEntity
    {
        private readonly IBaseRepository<TypeEntity> _repositorio;

        public BaseService(IBaseRepository<TypeEntity> repositorio)
        {
            _repositorio = repositorio;
        }

        // Confere as regras do validador. Se alguma falhar, lança um erro
        // com as mensagens, uma por linha.
        private static void Validar<TypeValidator>(TypeEntity entity)
            where TypeValidator : AbstractValidator<TypeEntity>, new()
        {
            var resultado = new TypeValidator().Validate(entity);
            if (!resultado.IsValid)
            {
                var mensagens = resultado.Errors.Select(erro => erro.ErrorMessage);
                throw new InvalidOperationException(string.Join(Environment.NewLine, mensagens));
            }
        }

        public TypeEntity Create<TypeValidator>(TypeEntity entity)
            where TypeValidator : AbstractValidator<TypeEntity>, new()
        {
            try
            {
                Validar<TypeValidator>(entity);
                _repositorio.Create(entity);
                return entity;
            }
            catch
            {
                _repositorio.Descartar();
                throw;
            }
        }

        public TypeEntity Update<TypeValidator>(TypeEntity entity)
            where TypeValidator : AbstractValidator<TypeEntity>, new()
        {
            try
            {
                Validar<TypeValidator>(entity);
                _repositorio.Update(entity);
                return entity;
            }
            catch
            {
                _repositorio.Descartar();
                throw;
            }
        }

        public TypeEntity? ReadById(int id)
        {
            return _repositorio.ReadById(id);
        }

        public IList<TypeEntity> ReadAll()
        {
            return _repositorio.ReadAll();
        }

        public IList<TypeEntity> ReadAll(Expression<Func<TypeEntity, bool>> filtro)
        {
            return _repositorio.ReadAll(filtro);
        }

        public void Delete(int id)
        {
            try
            {
                _repositorio.Delete(id);
            }
            catch (Exception)
            {
                _repositorio.Descartar();
                throw new InvalidOperationException(
                    "Não foi possível excluir o registro. Ele pode estar sendo usado em outro cadastro.");
            }
        }
    }
}
