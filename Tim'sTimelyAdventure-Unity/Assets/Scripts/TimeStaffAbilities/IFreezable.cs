public interface IFreezable
{
    bool frozen { get; }

    void OnFreeze();
    void OnUnfreeze();
}
