using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using ImagePluginFramework.Interfaces;

namespace ImagePluginFramework.Services
{
    public class PluginRegistry
    {
        private readonly Dictionary<string, Type> _plugins = new();

        public void RegisterPlugin(string name, Type type)
        {
            if (!typeof(IEffect).IsAssignableFrom(type))
                throw new ArgumentException($"{type.Name} does not implement IEffect.");

            _plugins[name] = type;
        }

        public IEffect CreatePlugin(string name)
        {
            if (!_plugins.ContainsKey(name))
                throw new KeyNotFoundException($"Plugin {name} not found.");

            return (IEffect)Activator.CreateInstance(_plugins[name]);
        }

        public void LoadFromConfig(string configPath)
        {
            if (!File.Exists(configPath))
                throw new FileNotFoundException("Config file not found", configPath);

            string json = File.ReadAllText(configPath);
            var plugins = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            foreach (var kvp in plugins)
            {
                Type type = null;

                // 1. Пробуем Type.GetType() (требует полное имя с сборкой)
                type = Type.GetType(kvp.Value);

                // 2. Если не найдено, ищем в текущей сборке
                if (type == null)
                {
                    type = Assembly.GetExecutingAssembly().GetType(kvp.Value);
                }

                // 3. Если все ещё не найдено, ищем во всех загруженных сборках
                if (type == null)
                {
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        type = asm.GetType(kvp.Value);
                        if (type != null) break;
                    }
                }

                // Если не нашли — выбрасываем ошибку
                if (type == null)
                    throw new TypeLoadException($"Could not load type {kvp.Value}");

                // Регистрируем плагин
                RegisterPlugin(kvp.Key, type);
            }
        }
    }
}
