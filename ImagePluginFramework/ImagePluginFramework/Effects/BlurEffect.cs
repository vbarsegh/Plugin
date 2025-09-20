using System;
using ImagePluginFramework.Interfaces;
using ImagePluginFramework.Models;

namespace ImagePluginFramework.Effects
{
    public class BlurEffect : IEffect
    {
        public string Name => "Blur";

        public void Apply(Image image, object parameter = null)
        {
            Console.WriteLine($"[Blur] Applying blur {parameter}px to image {image.Id}");
        }
    }
}