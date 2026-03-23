using System.Data;
using HelloWorld.ServiceExample.CommonExtensions;
using HelloWorld.ServiceExample.Entity;

namespace HelloWorld.ServiceExample.Services;

public abstract class BaseEntityService<TEntity, TListFilter>
    where TEntity : BaseEntity
{
    protected IList<TEntity> Entities = new List<TEntity>();

    public virtual List<TEntity> GetList(TListFilter listFilter)
    {
        return FilterList(listFilter, Entities);
    }

    protected abstract List<TEntity> FilterList(TListFilter listFilter, IList<TEntity> list);
    
    public void Create(TEntity entity)
    {
        var existing = Entities.FirstOrDefault(p => p.Id == entity.Id);
        if (existing != null)
        {
            throw new ConstraintException($"Запись с таким Id уже существует: {entity.Id}");
        }

        Entities.Add(entity);
    }

    public TEntity Read(Guid id)
    {
        var entity = Entities.FirstOrDefault(p => p.Id == id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Запись с таким Id не найдена: {id}");
        }

        return entity;
    }

    public void Update(TEntity entity)
    {
        var existingPersonIndex = Entities.IndexOf(p => p.Id == entity.Id);
        if (existingPersonIndex == -1)
        {
            throw new KeyNotFoundException($"Запись с таким Id не найдена: {entity.Id}");
        }

        Entities[existingPersonIndex] = entity;
    }

    public void Delete(Guid id)
    {
        var person = Entities.FirstOrDefault(p => p.Id == id);
        if (person == null)
        {
            throw new KeyNotFoundException($"Запись с таким Id не найдена: {id}");
        }

        Entities.Remove(person);
    }
}