using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class LocalsaveManager : MyObj
{
    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "farm_save.json");
    private string SaveFileForPlayer => Path.Combine(Application.persistentDataPath, "player_save.json");
    public void SaveToJson(FarmeSaveDate data)
    {
        if (data == null) return;
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(this.SaveFilePath, json);
    }

    public FarmeSaveDate LoadFromJson()
    {
        if (!File.Exists(this.SaveFilePath))
        {
            return new FarmeSaveDate();
        }

        string json = File.ReadAllText(this.SaveFilePath);
        FarmeSaveDate data = JsonUtility.FromJson<FarmeSaveDate>(json);
        return data ?? new FarmeSaveDate();
    }

    public void SavePlayerToJson(PlayerSaveDate data)
    {
        if (data == null) return;
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(this.SaveFileForPlayer, json);
    }

    public PlayerSaveDate LoadPLayerFromJson()
    {
        if (!File.Exists(this.SaveFileForPlayer))
        {
            return new PlayerSaveDate();
        }

        string json = File.ReadAllText(this.SaveFileForPlayer);
        PlayerSaveDate data = JsonUtility.FromJson<PlayerSaveDate>(json);
        return data ?? new PlayerSaveDate();
    }
}
