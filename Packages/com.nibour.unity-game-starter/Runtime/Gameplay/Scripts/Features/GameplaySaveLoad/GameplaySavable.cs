using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.SceneManagement;

using UnityGameStarter.ActivateDataStatics;
using UnityGameStarter.Math.TransformStatics;

using UnityGameStarter.SceneManagement;
using UnityGameStarter.SaveAndLoad;
using UnityGameStarter.SingletonPattern;

using UnityGameStarter.Gameplay.Object;

namespace UnityGameStarter.Gameplay.GameplaySaveLoad 
{
    public abstract class GameplaySavable<TSingleton, TEntity, TSaveData> 
        : Singleton<TSingleton>, ISavable<TSaveData>
        where TSingleton : GameplaySavable<TSingleton, TEntity, TSaveData> 
        where TEntity : Behaviour where TSaveData : GameplaySaveData
    {
        [SerializeField] private TEntity reference;
        [SerializeField] private bool refreshEntitiesDuringUpdate = false;

        private readonly HashSet<TEntity> _entities = new();

        protected IReadOnlyCollection<TEntity> Entities => _entities;
        public virtual string FileName => "UnityGameStarterSaveData";

        protected abstract TSaveData SaveData { get; }

        protected override void Awake()
        {
            base.Awake();
            EnableDontDestroyOnLoad();

            InitializeEntities();
            SceneFacade.Instance.BindSceneLoadStart(InitializeEntities);
        }

        private void Update() 
        {
            if (refreshEntitiesDuringUpdate)
                InitializeEntities();

            OnUpdate();
        }

        protected virtual void OnUpdate() { }

        private void InitializeEntities(Scene scene, LoadSceneMode mode)
            => InitializeEntities();

        private void InitializeEntities() 
        {
            foreach (var entity in FindObjectsByType<TEntity>(FindObjectsInactive.Include))
                RecordEntity(entity);
        }

        public void RecordEntity(TEntity entity) 
        {
            if (entity == null) return;

            _entities.Add(entity);
        }

        public TSaveData Capture()
        {
            TSaveData data = SaveData;

            foreach (var entity in _entities)
            {
                if (entity == null) continue;

                data.AddData(new EntityData
                {
                    id = entity.GetEntityId(),
                    position = entity.transform.position,
                    rotation = entity.transform.rotation,
                    scale = entity.transform.lossyScale,
                    activateState = entity.GetActivateState()
                });
            }

            foreach (var ghostData in EntityGhostManager.Ghosts) 
            {
                if (data.HasData(ghostData.id)) continue;
                
                data.AddData(ghostData);
            }

            OnCapture(data);
            return data;
        }

        protected virtual void OnCapture(TSaveData data) { }

        public void OnLoaded(TSaveData data)
        {
            foreach (var entity in _entities) 
            {
                if (entity == null) continue;

                if (!data.HasData(entity.GetEntityId()))
                    Destroy(entity.gameObject);
            }
            
            foreach (var saved in data.Entities.ToArray())
            {
                TEntity entity = FindEntity(saved.id);

                if (saved.activateState.IsDestroyed())
                {
                    if (entity != null)
                        Destroy(entity.gameObject);
                    
                    data.RemoveData(saved);
                    continue;
                }

                if (entity == null)
                {
                    data.RemoveData(saved);
                    
                    if (reference == null) continue;

                    entity = Instantiate(reference);

                    if (entity == null) continue;

                    _entities.Add(entity);
                }

                entity.transform.SetPositionAndRotation(saved.position, saved.rotation);
                entity.transform.SetLossyScale(saved.scale);

                entity.gameObject.SetActive(saved.activateState.IsActivated());
            }

            OnLoadingFinshed(data);
        }

        protected virtual void OnLoadingFinshed(TSaveData data) { }

        public TEntity FindEntity(EntityId id) 
        {
            if (!id.IsValid()) return null;
            
            return _entities.FirstOrDefault((x) => x != null && x.GetEntityId() == id);
        }
    }
}