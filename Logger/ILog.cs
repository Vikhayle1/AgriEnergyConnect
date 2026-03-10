using Microsoft.AspNetCore.Mvc;

namespace AgriEnergyConnect.Logger
{
    public interface ILog
    {
        void LogException(string message);
    }
}