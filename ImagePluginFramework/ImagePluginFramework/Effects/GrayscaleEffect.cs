using System;
using ImagePluginFramework.Interfaces;
using ImagePluginFramework.Models;

namespace ImagePluginFramework.Effects
{
    public class GrayscaleEffect : IEffect
    {
        public string Name => "Grayscale";

        public void Apply(Image image, object parameter = null)
        {
            Console.WriteLine($"[Grayscale] Converting image {image.Id} to grayscale");
        }
    }
}