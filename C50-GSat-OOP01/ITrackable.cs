namespace C50_GSat_OOP05
{
    #region ITrackable Interface
    /// <summary>Contract for anything whose tracking status can be read.</summary>
    public interface ITrackable
    {
        string GetTrackingStatus();
    }
    #endregion
}