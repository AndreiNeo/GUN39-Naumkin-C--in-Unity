public class MoveData
{
    public Cell Destination;
    public Unit CapturedUnit;

    public bool IsCapture => CapturedUnit != null;
}
