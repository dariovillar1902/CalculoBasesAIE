namespace CalculoBasesAIE.Exceptions
{
    // Los datos de la base no permiten dimensionarla (por ejemplo, la carga admisible
    // no alcanza a cubrir el peso del suelo sobre la base). Se devuelve como 422.
    public sealed class BaseNoCalculableException(string message) : Exception(message);
}
