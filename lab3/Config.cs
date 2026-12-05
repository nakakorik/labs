using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace lab3
{
    public class Config
    {
        private static Config instance = null;

        private readonly Dictionary<string, string> _settings;

        public Config()
        {

            _settings = new Dictionary<string, string>
            {
                { "Environment", "Prod" },
                { "ConnectionString", "Conntection" },
                { "OS", "Win" }
            };
            Console.WriteLine("Конфигурация загружена");
        }

        public static Config getInstance()
        {
            if (instance == null)
            {
                instance = new Config();
            }
            return instance;
        }

        public string GetSetting(string key) =>
            _settings.TryGetValue(key, out var value) ? value : "Not Found";

        public void SetSetting(string key, string value) =>
            _settings[key] = value;
    }
}

