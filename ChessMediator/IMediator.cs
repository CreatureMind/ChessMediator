namespace ChessMediator;

public interface IMediator<T> where T : Mediator
{
    public T Mediator { get; set; }
}