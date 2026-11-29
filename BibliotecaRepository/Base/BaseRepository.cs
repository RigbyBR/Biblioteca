using System.Linq.Expressions;
using Biblioteca.Base;
using BibliotecaRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaRepository.Base
{
    public class BaseRepository<TypeEntity> : IBaseRepository<TypeEntity> where TypeEntity : BaseEntity
    {
        private readonly BibliotecaContext _contexto;

        public BaseRepository(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Monta a consulta já trazendo os objetos relacionados
        // (por exemplo: o Livro vem junto com a sua Categoria).
        private IQueryable<TypeEntity> ConsultaComRelacionados()
        {
            IQueryable<TypeEntity> consulta = _contexto.Set<TypeEntity>();

            var tipo = _contexto.Model.FindEntityType(typeof(TypeEntity));
            if (tipo is null)
                return consulta;

            foreach (var navegacao in tipo.GetNavigations())
                consulta = consulta.Include(navegacao.Name);

            return consulta;
        }

        public void Create(TypeEntity entity)
        {
            _contexto.Add(entity);
            _contexto.SaveChanges();
        }

        public TypeEntity? ReadById(int id)
        {
            return ConsultaComRelacionados().FirstOrDefault(x => x.Id == id);
        }

        public IList<TypeEntity> ReadAll()
        {
            return ConsultaComRelacionados().ToList();
        }

        public IList<TypeEntity> ReadAll(Expression<Func<TypeEntity, bool>> filtro)
        {
            return ConsultaComRelacionados().Where(filtro).ToList();
        }

        public void Update(TypeEntity entity)
        {
            // Se o objeto já veio do banco por este contexto, o EF percebe sozinho
            // o que mudou. Só precisamos avisar quando o objeto é "de fora".
            if (_contexto.Entry(entity).State == EntityState.Detached)
                _contexto.Update(entity);

            _contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = ReadById(id);
            if (entity is null)
                return;

            _contexto.Remove(entity);
            _contexto.SaveChanges();
        }

        // Esquece tudo o que foi alterado e ainda não foi salvo.
        public void Descartar()
        {
            _contexto.ChangeTracker.Clear();
        }
    }
}
