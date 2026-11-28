namespace FlappyBird.Services;

/// <summary>
/// En yüksek skoru küçük bir metin dosyasında saklar.
/// Konum: %AppData%\FlappyBird\highscore.txt
/// </summary>
public class HighScoreStore
{
    public string FilePath { get; }

    public HighScoreStore(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "FlappyBird",
            "highscore.txt");
    }

    /// <summary>Kayıtlı skoru okur. Dosya yoksa veya bozuksa 0 döner.</summary>
    public int Load()
    {
        try
        {
            if (File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath).Trim(), out int score) && score > 0)
            {
                return score;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Okunamıyorsa sıfırdan başlanır; oyun bu yüzden durmamalı.
        }

        return 0;
    }

    /// <summary>Skoru kaydeder. Başarısız olursa false döner (oyun devam eder).</summary>
    public bool Save(int score)
    {
        try
        {
            string? directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(FilePath, score.ToString());
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
