using System.Text.Json;

namespace YSMemiCardsTests.Data;

[TestClass]
[DoNotParallelize]
public class CardTests
{
    [TestMethod]
    public void TestCard()
    {
        var card = new YSMemiCardsApp.Data.Card
        {
            Word = "Hello",
            Translations = "Hola, Bonjour",
            CreatedAt = DateTime.UtcNow,
            LastTimeUsed = DateTime.UtcNow
        };
        var json = JsonSerializer.Serialize(card);
        Console.WriteLine(json);

        Assert.IsNotNull(json);

        var deserializedCard = JsonSerializer.Deserialize<YSMemiCardsApp.Data.Card>(json);
        Assert.IsNotNull(deserializedCard);

        Assert.AreEqual(card.Word, deserializedCard!.Word);
        Assert.AreEqual(card.Translations, deserializedCard!.Translations);
        Assert.AreEqual(card.CreatedAt, deserializedCard!.CreatedAt);
        Assert.AreEqual(card.LastTimeUsed, deserializedCard!.LastTimeUsed);
    }

    [TestMethod]
    public void TestCardEquality()
    {
        var card1 = new YSMemiCardsApp.Data.Card
        {
            Word = "Hello",
            Translations = "Hola, Bonjour",
            CreatedAt = DateTime.UtcNow,
            LastTimeUsed = DateTime.UtcNow
        };
        var card2 = new YSMemiCardsApp.Data.Card
        {
            Word = "Hello",
            Translations = "Hola, Bonjour 222",
            CreatedAt = DateTime.UtcNow,
            LastTimeUsed = DateTime.UtcNow,
            Level = YSMemiCardsApp.Data.DifficultyLevel.Easy
        };
        Assert.AreEqual(card1, card2);

        card2.Word = "Not Hello";
        Assert.AreNotEqual(card1, card2);
    }


}
