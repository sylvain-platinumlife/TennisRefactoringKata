
namespace Tennis.Application
{
    public interface ITennisGame
    {
        void WonPoint(string playerName);
        string GetScore();
    }
}
