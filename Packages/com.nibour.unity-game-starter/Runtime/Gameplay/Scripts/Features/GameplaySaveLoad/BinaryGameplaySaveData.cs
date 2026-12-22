using System.IO;
using UnityEngine;
using UnityGameStarter.CommonData;
using UnityGameStarter.Gameplay.Object;
using UnityGameStarter.SaveAndLoad;

namespace UnityGameStarter.Gameplay.GameplaySaveLoad
{
    public class BinaryGameplaySaveData : GameplaySaveData, IBinarySaveData
    {
        public void Write(BinaryWriter writer)
        {
            writer.Write(Entities.Count);

            foreach (var entity in Entities)
            {
                writer.Write(EntityId.ToULong(entity.id));

                writer.Write(entity.position.x);
                writer.Write(entity.position.y);
                writer.Write(entity.position.z);

                writer.Write(entity.rotation.x);
                writer.Write(entity.rotation.y);
                writer.Write(entity.rotation.z);
                writer.Write(entity.rotation.w);

                writer.Write(entity.scale.x);
                writer.Write(entity.scale.y);
                writer.Write(entity.scale.z);

                writer.Write((int)entity.activateState);
            }
        }

        public void Read(BinaryReader reader)
        {
            Clear();

            int count = reader.ReadInt32();

            for (int i = 0; i < count; i++)
            {
                AddData(new EntityData
                {
                    id = EntityId.FromULong(reader.ReadUInt64()),

                    position = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()),
                    rotation = new Quaternion(
                        reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()),
                    scale = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()),
                    activateState = (ActivateState)reader.ReadInt32()
                });
            }
        }
    }
}