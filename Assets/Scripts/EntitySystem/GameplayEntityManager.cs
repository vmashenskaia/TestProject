using System.Collections.Generic;

namespace VM.EntitySystem
{
    public class GameplayEntityManager
    {
        private readonly Dictionary<int, GameplayEntity> _entities = new();
        private readonly List<GameplayEntity> _activeEntities = new();

        public IReadOnlyDictionary<int, GameplayEntity> Entities => _entities;
        public IReadOnlyList<GameplayEntity> ActiveEntities => _activeEntities;
        
        public bool Register(GameplayEntity entity)
        {
            if (entity == null || _entities.ContainsKey(entity.Id))
                return false;

            _entities.Add(entity.Id, entity);

            if (entity.IsActive)
                _activeEntities.Add(entity);

            return true;
        }
        
        public bool TryGet(int id, out GameplayEntity entity)
            => _entities.TryGetValue(id, out entity);
        
        public IReadOnlyList<GameplayEntity> GetActiveEntities()
            => _activeEntities;
        
        public void SetStatus(int id, GameplayEntityStatus status)
        {
            if (!_entities.TryGetValue(id, out GameplayEntity entity))
                return;

            if (entity.Status == status)
                return;

            entity.SetStatus(status);
            UpdateActiveList(entity);
        }
        
        public void Disable(int id)
            => SetStatus(id, GameplayEntityStatus.Disabled);
        
        public void Remove(int id)
        {
            if (!_entities.TryGetValue(id, out GameplayEntity entity))
                return;

            _activeEntities.Remove(entity);
            _entities.Remove(id);
        }
        
        public void Clear()
        {
            _entities.Clear();
            _activeEntities.Clear();
        }

        private void UpdateActiveList(GameplayEntity entity)
        {
            if (entity.IsActive)
            {
                if (!_activeEntities.Contains(entity))
                    _activeEntities.Add(entity);
            }
            else
            {
                _activeEntities.Remove(entity);
            }
        }
    }
}