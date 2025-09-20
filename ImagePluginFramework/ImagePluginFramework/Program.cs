using System;
using System.Collections.Generic;
using System.IO;
using ImagePluginFramework.Models;
using ImagePluginFramework.Services;

namespace ImagePluginFramework
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Устанавливаем консоль в UTF-8, чтобы кириллица отображалась правильно
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Определяем путь к plugins.json относительно папки с exe
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins.json");

            // Проверяем, существует ли файл
            if (!File.Exists(configPath))
            {
                // Если нет, создаём примерный JSON
                File.WriteAllText(configPath,
@"{
  ""Resize"": ""ImagePluginFramework.Effects.ResizeEffect"",
  ""Blur"": ""ImagePluginFramework.Effects.BlurEffect"",
  ""Grayscale"": ""ImagePluginFramework.Effects.GrayscaleEffect""
}");
                Console.WriteLine("plugins.json не найден. Создан новый примерный файл.");
            }

            var registry = new PluginRegistry();
            registry.LoadFromConfig(configPath);

            var processor = new ImageProcessor(registry);


            var img1 = new Image("Image#1");
            processor.AddJob(img1, new List<EffectConfig>
            {
                new EffectConfig("Resize", 100),
                new EffectConfig("Blur", 2)
            });

            var img2 = new Image("Image#2");
            processor.AddJob(img2, new List<EffectConfig>
            {
                new EffectConfig("Resize", 100)
            });

            var img3 = new Image("Image#3");
            processor.AddJob(img3, new List<EffectConfig>
            {
                new EffectConfig("Resize", 150),
                new EffectConfig("Blur", 5),
                new EffectConfig("Grayscale")
            });

            processor.ProcessAll();
            Console.ReadKey();
        }
    }
}
