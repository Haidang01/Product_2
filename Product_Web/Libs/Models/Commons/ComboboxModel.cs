namespace Libs.Models.Commons
{
    public class ComboboxModel
    {
        public object Value { get; set; }

        public string Label { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public ComboboxModel() { }
        public ComboboxModel(object value, string label)
        {
            this.Value = value;
            this.Label = label;
        }
    }
}
