using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class SaveSystem
{
    public const int MaxActiveDigimons = 2;
    private const string SaveFileName = "player_save.json";

    private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    public static PlayerSaveData Load()
    {
        if (!File.Exists(SavePath))
        {
            return new PlayerSaveData();
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new PlayerSaveData();
            }

            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);
            return data ?? new PlayerSaveData();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Falha ao carregar save: {ex.Message}");
            return new PlayerSaveData();
        }
    }

    public static void Save(PlayerSaveData data)
    {
        if (data == null)
        {
            data = new PlayerSaveData();
        }

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Falha ao salvar save: {ex.Message}");
        }
    }

    public static DigimonProgressData GetActiveProgressByDigimonId(PlayerSaveData save, string digimonId)
    {
        if (save == null || string.IsNullOrWhiteSpace(digimonId))
        {
            return null;
        }

        return save.activeDigimons.FirstOrDefault(progress =>
            progress != null &&
            progress.lifecycleState == DigimonLifecycleState.Active &&
            progress.digimonId == digimonId);
    }

    public static bool HasFreeActiveSlot(PlayerSaveData save)
    {
        if (save == null)
        {
            return true;
        }

        int activeCount = save.activeDigimons.Count(progress =>
            progress != null && progress.lifecycleState == DigimonLifecycleState.Active);

        return activeCount < MaxActiveDigimons;
    }

    public static DigimonProgressData CreateNewProgress(string digimonId)
    {
        string timestamp = DateTime.UtcNow.ToString("o");
        return new DigimonProgressData
        {
            digimonId = digimonId,
            faseAtual = 0,
            lifecycleState = DigimonLifecycleState.Active,
            createdAtUtc = timestamp,
            lastUpdatedAtUtc = timestamp,
            stats = new DigimonStatsData()
        };
    }

    public static void TouchProgress(DigimonProgressData progress)
    {
        if (progress == null)
        {
            return;
        }

        progress.lastUpdatedAtUtc = DateTime.UtcNow.ToString("o");
    }

    public static void UpsertProgress(PlayerSaveData save, DigimonProgressData progress)
    {
        if (save == null || progress == null || string.IsNullOrWhiteSpace(progress.digimonId))
        {
            return;
        }

        for (int i = 0; i < save.activeDigimons.Count; i++)
        {
            DigimonProgressData current = save.activeDigimons[i];
            if (current != null && current.digimonId == progress.digimonId)
            {
                save.activeDigimons[i] = progress;
                return;
            }
        }

        save.activeDigimons.Add(progress);
    }

    public static bool RemoveProgressByDigimonId(PlayerSaveData save, string digimonId)
    {
        if (save == null || string.IsNullOrWhiteSpace(digimonId))
        {
            return false;
        }

        for (int i = save.activeDigimons.Count - 1; i >= 0; i--)
        {
            DigimonProgressData current = save.activeDigimons[i];
            if (current != null && current.digimonId == digimonId)
            {
                save.activeDigimons.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public static bool ResetDigimonProgress(string digimonId)
    {
        PlayerSaveData save = Load();
        bool removed = RemoveProgressByDigimonId(save, digimonId);
        if (removed)
        {
            Save(save);
        }

        return removed;
    }
}
