using ImagePluginFramework.Models;

namespace ImagePluginFramework.Interfaces
{
    public interface IEffect
    {
        string Name { get; }
        void Apply(Image image, object parameter = null);
    }
}//ov realizacrec ays interface hamarvuma plagin,isk Apply metody hmpt realizacvac plagini(orinak Resize classi) effektna.