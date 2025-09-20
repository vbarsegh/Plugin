using System;

namespace ImagePluginFramework.Models
{
    public class Image
    {
        public string Id { get; set; }
        public byte[] Data { get; set; } // Simulated image data (could be file path or actual bytes)

        public Image(string id)
        {
            Id = id;
            Data = new byte[0];
        }
    }
}