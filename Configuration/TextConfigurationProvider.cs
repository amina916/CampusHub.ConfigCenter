using System.Text;

namespace CampusHub.ConfigCenter.Configuration;

public class TextConfigurationProvider : ConfigurationProvider
{
    private readonly string _filePath;

    public TextConfigurationProvider(string filePath)
    {
        _filePath = filePath;
    }

    public override void Load()
    {
        var data = new Dictionary<string, string?>();
        
        if (!File.Exists(_filePath))
        {
            return;
        }

        var lines = File.ReadAllLines(_filePath, Encoding.UTF8);
        
        for (int i = 0; i < lines.Length; i += 2)
        {
            if (i + 1 < lines.Length)
            {
                var key = lines[i].Trim();
                var value = lines[i + 1].Trim();
                if (!string.IsNullOrEmpty(key))
                {
                    data[key] = value;
                }
            }
        }
        
        Data = data;
    }
}