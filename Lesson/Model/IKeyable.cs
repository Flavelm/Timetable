namespace Lesson.Model;

public interface IKeyable
{
    //NOT RANDOM!!! Depends on the values in the model! The model MUST be IMMUTABLE!!!
    //Calculated value. Is the MD5 of all fields of the object;
    public Guid? Id { get; }
    public void ComputeId();
}
