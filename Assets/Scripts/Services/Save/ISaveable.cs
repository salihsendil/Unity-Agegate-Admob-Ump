public interface ISaveable
{
    public SaveType GetSaveType { get; }
    public void SaveData();
    public void LoadData();
}