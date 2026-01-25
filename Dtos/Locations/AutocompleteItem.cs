namespace MinhaCasaMinhaDivida.Dtos.Locations
{
    public class AutocompleteItem<T>
    {
        public T? Entity { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCreate { get; set; }
    }


}
