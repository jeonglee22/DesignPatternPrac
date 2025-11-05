public interface ISortContext<T>
{
    public void SetStrategy(ISortStrategy<T> sortStrategy);
    public void Sort(T[] values);
}
