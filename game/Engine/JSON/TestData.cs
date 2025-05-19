namespace Blok3Game.Engine.JSON;
public class TestData : DataPacket
{
    public string TestText { get; set; }

    public TestData() : base()
    {
        EventName = "test data";
    }
    public TestData(string testText) : base()
    {
        EventName = "test data";
        TestText = testText;
    }
}