using System;
using System.Collections.Generic;
using ImagePluginFramework.Models;
using ImagePluginFramework.Interfaces;

namespace ImagePluginFramework.Services
{
    public class ImageProcessor
    {
        private readonly PluginRegistry _pluginRegistry;
        private readonly Dictionary<string, (Image Image, List<EffectConfig> Effects)> _jobs = new();

        public ImageProcessor(PluginRegistry registry)
        {
            _pluginRegistry = registry;
        }

        public void AddJob(Image image, List<EffectConfig> effects)
        {
            _jobs[image.Id] = (image, effects);
        }

        public void ProcessAll()
        {
            foreach (var kvp in _jobs)
            {
                string id = kvp.Key;
                var (image, effects) = kvp.Value;

                Console.WriteLine($"Processing image {id}");
                foreach (var effectConfig in effects)
                {
                    var plugin = _pluginRegistry.CreatePlugin(effectConfig.EffectName);
                    plugin.Apply(image, effectConfig.Parameter);
                }
                Console.WriteLine($"Finished {id}\n");
            }
        }
    }
}
