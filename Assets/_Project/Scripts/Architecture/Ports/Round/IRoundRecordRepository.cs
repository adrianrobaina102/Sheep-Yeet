using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Ports.Round
{
    public interface IRoundRecordRepository
    {
        RoundRecordData Load(string boardKey);
        void Save(RoundRecordData data);
    }
}
