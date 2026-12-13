using Service;

namespace Tests.Services
{
    public class PassServiseTests
    {
        private const int WeakestScore = 0;
        private const int StrongestScore = 4;

        private readonly passServise _service = new();

        [Fact]
        public void Post_EmptyPassword_ReturnsZero()
        {
            int score = _service.Post("");

            Assert.Equal(WeakestScore, score);
        }

        [Fact]
        public void Post_CommonPassword_ReturnsWeakestScore()
        {
            int score = _service.Post("password");

            Assert.Equal(WeakestScore, score);
        }

        [Fact]
        public void Post_LongRandomPassword_ReturnsStrongestScore()
        {
            int score = _service.Post("xK#9vLq!2mPz@7Rw");

            Assert.Equal(StrongestScore, score);
        }

        [Fact]
        public void Post_StrongerPassword_ScoresHigherThanWeaker()
        {
            int weak = _service.Post("abc123");
            int strong = _service.Post("Blue-Lamp_River_42!");

            Assert.True(strong > weak);
        }
    }
}
