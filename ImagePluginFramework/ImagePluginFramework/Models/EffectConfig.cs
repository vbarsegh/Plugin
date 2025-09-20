namespace ImagePluginFramework.Models
{
    public class EffectConfig
    {
        public string EffectName { get; set; }
        public object Parameter { get; set; }//effectnery karox en parametrer unenal

        public EffectConfig(string effectName, object parameter = null)
        {
            EffectName = effectName;
            Parameter = parameter;
        }
    }
}