// This is not a component. It is a contract that other scripts can implement.
// It defines what any media trigger MUST be able to do.
public interface IMediaTrigger
{
    // Any class that implements this interface MUST have a StopPlayback method.
    void StopPlayback();
}