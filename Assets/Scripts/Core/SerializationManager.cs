using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Core
{
    public static class SerializationManager
    {
        private static readonly string SavePath = Application.persistentDataPath + "/saves/Save.save";

        public static void Save(object saveData)
        {
            try
            {
                BinaryFormatter formatter = GetBinaryFormatter();

                string dir = Path.GetDirectoryName(SavePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                using (FileStream fileStream = File.Create(SavePath))
                {
                    formatter.Serialize(fileStream, saveData);
                }

                Debug.Log($"[SerializationManager] Data saved to {SavePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SerializationManager] Save failed: {e.Message}");
            }
        }

        public static object Load()
        {
            if (!File.Exists(SavePath))
            {
                Debug.LogWarning("[SerializationManager] Save file not found.");
                return null;
            }

            try
            {
                BinaryFormatter formatter = GetBinaryFormatter();

                using (FileStream fileStream = File.Open(SavePath, FileMode.Open))
                {
                    object save = formatter.Deserialize(fileStream);
                    Debug.Log($"[SerializationManager] Data loaded from {SavePath}");
                    return save;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SerializationManager] Load failed: {e.Message}");
                return null;
            }
        }

        private static BinaryFormatter GetBinaryFormatter()
        {
            return new BinaryFormatter();
        }
    }
}
