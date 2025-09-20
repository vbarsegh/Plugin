using System;
using ImagePluginFramework.Interfaces;
using ImagePluginFramework.Models;

namespace ImagePluginFramework.Effects
{
    public class ResizeEffect : IEffect
    {
        public string Name => "Resize";

        public void Apply(Image image, object parameter = null)
        {
            Console.WriteLine($"[Resize] Resizing image {image.Id} to {parameter}px");
        }
    }
}