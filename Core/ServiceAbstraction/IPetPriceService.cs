namespace ServiceAbstraction
{
    public interface IPetPriceService
    {
        Task<string> PredictAsync(float[] features);
    }
}
